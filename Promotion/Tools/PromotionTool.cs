
using Credera.Commerce.OpalTools.Models;
using Credera.Commerce.OpalTools.Promotion.Services;
using EPiServer.ServiceLocation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Optimizely.Opal.Tools;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Credera.Commerce.OpalTools.Promotion.Tools
{
    public class PromotionTool
    {

        private readonly IHttpContextAccessor _httpContextAccessor;
        private IPromotionService _promotionService;
        public PromotionTool(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
            _promotionService = ServiceLocator.Current.GetInstance<IPromotionService>();
        }

        [OpalTool(Name = "create_promotion")]
        [Description("Create a promotion in commerce connect suggestions for CMP This tool should be used when the user explicitly asks to 'create promotion', 'create discount', 'add promotion'")]
        public object CreatePromotion(CreatePromotionData dto)
        {

            try
            {
                var promotion = _promotionService.CreateGenericPromotion(dto.parameters);
                var responseData = new
                {
                    promotion.Name,
                    promotion.Description,
                    OrderAmount = promotion.Condition.Amounts[0].Amount,
                    DiscountPercentage = promotion.Discount.Percentage,
                    ValidFrom = promotion.Schedule.ValidFrom.ToString("yyyy-MM-dd"),
                    ValidTo = promotion.Schedule.ValidUntil.ToString("yyyy-MM-dd")
                };

                return new JsonResult(responseData); 
            }
            catch (ArgumentException ax)
            {
                return new JsonResult(ax.Message);
            }
        }
        [OpalTool(Name = "get_promotion")]
        [Description("Get promotion from commerce connect suggestions to invoke this tool should be used when the user explicitly asks to 'get promotion', 'retreive promotion', 'select promotion'")]
        public object GetPromotion(PromotionDataParams dto)
        {
            try
            {

                var promotion = _promotionService.GetPromotion(dto.parameters.Name);

                var responseData = new
                {
                    promotion.Name,
                    promotion.Description,
                    OrderAmount = promotion.Condition.Amounts[0].Amount,
                    DiscountPercentage = promotion.Discount.Percentage,
                    ValidFrom = promotion.Schedule.ValidFrom.ToString("yyyy-MM-dd"),
                    ValidTo = promotion.Schedule.ValidUntil.ToString("yyyy-MM-dd")
                };

                return new JsonResult(responseData); 
            }
            catch (ArgumentException ax)
            {
                return new JsonResult(ax.Message);
            }
        }
        [OpalTool(Name = "update_promotion")]
        [Description("Update a promotion in optimizely commerce plat form, this tool should be used when the user explicitly asks for 'update promotion', 'change promotion', 'alter promotion'")]
        public object UpdatePromotion(UpdatePromotionData dto)
        {
            var promotion = _promotionService.UpdatePromotion(dto.parameters);
            var responseData = new
            {
                promotion.Name,
                promotion.Description,
                OrderAmount = promotion.Condition.Amounts[0].Amount,
                DiscountPercentage = promotion.Discount.Percentage,
                ValidFrom = promotion.Schedule.ValidFrom.ToString("yyyy-MM-dd"),
                ValidTo = promotion.Schedule.ValidUntil.ToString("yyyy-MM-dd")
            };

            return new JsonResult(responseData);
        }

        [OpalTool(Name = "delete_promotion")]
        [Description("Delete a promotion in optimizely commerce plat form, this tool should be used when the user explicitly asks for 'delete promotion', 'remove promotion'")]
        public object DeletePromotion(PromotionDataParams dto)
        {
            return _promotionService.DeletePromotion(dto.parameters.Name);
        }

        [OpalTool(Name = "set_promotion_status")]
        [Description("Set promotion status in optimizely commerce plat form, this tool should be used when the user explicitly asks for 'set promotion status', update promotion status")]
        public object SetPromotionStatus(SetPromotionData dto)
        {
            return _promotionService.SetPromotionStatus(dto.parameters.PromotionContentId.Value, dto.parameters.IsActive);
        }
    }
}
