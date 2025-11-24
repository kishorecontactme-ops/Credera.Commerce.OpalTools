using Credera.Commerce.OpalTools.Models;
using EPiServer.Commerce.Marketing.Promotions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Credera.Commerce.OpalTools.Promotion.Services
{
    internal interface IPromotionService
    {
        SpendAmountGetOrderDiscount CreateGenericPromotion(CreatePromotionGenericDto dto);
        SpendAmountGetOrderDiscount UpdatePromotion(UpdatePromotionDto dto);
        object DeletePromotion(string promotionName);
        SpendAmountGetOrderDiscount GetPromotion(string promotionName);
        object SetPromotionStatus(int contentId, bool isActive);
    }
}
