using Credera.Commerce.OpalTools.Models;
using EPiServer;
using EPiServer.Commerce.Marketing;
using EPiServer.Commerce.Marketing.Promotions;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAccess;
using EPiServer.Security;
using EPiServer.ServiceLocation;
using Mediachase.Commerce;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Credera.Commerce.OpalTools.Promotion.Services
{
    [ServiceConfiguration(typeof(IPromotionService), Lifecycle = ServiceInstanceScope.Transient)]
    public class PromotionService : IPromotionService
    {
        private readonly IContentRepository _contentRepository;
        private readonly IContentTypeRepository _contentTypeRepository;
        private readonly IContentLoader _contentLoader;
        private readonly ICurrentMarket _currentMarket;
        private const int _campaignContentId = 8;

        public PromotionService(
            IContentRepository contentRepository,
            IContentTypeRepository contentTypeRepository,
            IContentLoader contentLoader,
            ICurrentMarket currentMarket)
        {
            _contentRepository = contentRepository;
            _contentTypeRepository = contentTypeRepository;
            _contentLoader = contentLoader;
            _currentMarket = currentMarket;
        }

        private ContentReference ResolveCampaign(int? campaignContentId)
        {
            // Resolve by numeric ID
            if (campaignContentId.HasValue)
            {
                var link = new ContentReference(campaignContentId.Value);
                if (_contentLoader.TryGet<IContent>(link, out var content))
                    return content.ContentLink;

                throw new ArgumentException($"CampaignContentId={campaignContentId.Value} does not resolve to a Campaign.");
            }

            throw new ArgumentException("CampaignContentId or CampaignContentGuid is required.");
        }

        private static void SetCoreFields(PromotionData promotion, PromotionBaseDto dto)
        {
            promotion.Name = dto.Name;
            promotion.IsActive = true;
            if (!string.IsNullOrWhiteSpace(dto.Description)) promotion.Description = dto.Description;
        }

        public SpendAmountGetOrderDiscount CreateGenericPromotion(CreatePromotionGenericDto dto)
        {
            var campaignLink = ResolveCampaign(_campaignContentId);

            var promo = _contentRepository.GetDefault<SpendAmountGetOrderDiscount>(campaignLink);

            SetCoreFields(promo, dto);

            var currency = new Currency(dto.Currency);

            // 1) Condition: at least one Money
            promo.Condition = promo.Condition ?? new PurchaseAmount();
            promo.Condition.Amounts = new List<Money>
            {
              new Money(dto.OrderAmount, currency)
            };

            // 2) Reward: pick percentage OR amounts (do NOT mix)
            promo.Discount = promo.Discount ?? new MonetaryReward();
            promo.Discount.UseAmounts = false;    // using Percentage reward
            promo.Discount.Percentage = dto.DiscountPercentage;             // 10% off order
                                                                            // Schedule patch

            if (!string.IsNullOrEmpty(dto.StartDate) || !string.IsNullOrEmpty(dto.EndDate))
            {
                promo.Schedule = promo.Schedule ?? new PromotionSchedule();
                promo.Schedule.UseCampaignDate = false;

                if (!string.IsNullOrEmpty(dto.StartDate))
                    promo.Schedule.ValidFrom = DateTime.SpecifyKind(DateTime.Parse(dto.StartDate), DateTimeKind.Utc);

                if (!string.IsNullOrEmpty(dto.EndDate))
                    promo.Schedule.ValidUntil = DateTime.SpecifyKind(DateTime.Parse(dto.EndDate), DateTimeKind.Utc);
            }


            var saved = _contentRepository.Save(promo, EPiServer.DataAccess.SaveAction.Publish, AccessLevel.NoAccess);
            return promo;
        }

        public SpendAmountGetOrderDiscount GetPromotion(string promotionName)
        {
            var campaignLink = ResolveCampaign(_campaignContentId);
            var promos = _contentRepository.GetChildren<SpendAmountGetOrderDiscount>(campaignLink);
            var targetPromo = promos.Where(p => p.Name.Equals(promotionName, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();

            return targetPromo;
        }

        public SpendAmountGetOrderDiscount UpdatePromotion(UpdatePromotionDto dto)
        {
            var contentId = dto.PromotionContentId.Value;
            var link = new ContentReference(contentId);

            if (!_contentLoader.TryGet(link, out PromotionData? existing))
                throw new InvalidOperationException($"Promotion: {contentId} not found.");

            var promo = (SpendAmountGetOrderDiscount)existing.CreateWritableClone();

            if (!string.IsNullOrWhiteSpace(dto.Name)) promo.Name = dto.Name;
            if (!string.IsNullOrWhiteSpace(dto.Description)) promo.Description = dto.Description;
            SetCoreFields(promo, dto);

            // Schedule patch
            if (!string.IsNullOrEmpty(dto.StartDate) || !string.IsNullOrEmpty(dto.EndDate))
            {
                promo.Schedule = promo.Schedule ?? new PromotionSchedule();
                promo.Schedule.UseCampaignDate = false;

                if (!string.IsNullOrEmpty(dto.StartDate))
                    promo.Schedule.ValidFrom = DateTime.SpecifyKind(DateTime.Parse(dto.StartDate), DateTimeKind.Utc);

                if (!string.IsNullOrEmpty(dto.EndDate))
                    promo.Schedule.ValidUntil = DateTime.SpecifyKind(DateTime.Parse(dto.EndDate), DateTimeKind.Utc);
            }

            _contentRepository.Save(promo, SaveAction.Publish);
            return promo;
        }

        public object DeletePromotion(string promotionName)
        {
            try
            {
                var campaignLink = ResolveCampaign(_campaignContentId);
                var promos = _contentRepository.GetChildren<SpendAmountGetOrderDiscount>(campaignLink);
                var targetPromo = promos.Where(p => p.Name.Equals(promotionName, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                if(targetPromo ==  null)
                    return $"Promotion {promotionName} has not been found.";
                var link = new ContentReference(targetPromo.ContentLink.ID);
                _contentRepository.Delete(link, true);
                return $"Promotion {promotionName} has been deleted successfully.";
            }
            catch (Exception ex)
            {
                return $"Could not delete the promotion {promotionName}. Error {ex.Message}";
            }
        }

        public object SetPromotionStatus(int contentId, bool isActive)
        {
            try
            {
                var link = new ContentReference(contentId);

                if (!_contentLoader.TryGet(link, out PromotionData? existing))
                    throw new InvalidOperationException($"Promotion {contentId} not found.");
                if(existing == null)
                    return $"Promotion with id {contentId} has not been found.";
                var writable = (PromotionData)existing.CreateWritableClone();
                writable.IsActive = isActive;

                _contentRepository.Save(writable, SaveAction.Publish);
                return $"Promotion {contentId} status has been update to {isActive} successfully.";
            }
            catch (Exception ex)
            {

                return $"Could update the promotion {contentId} status. Error {ex.Message}";
            }
        }
    }
}
