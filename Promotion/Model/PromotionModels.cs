
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace Credera.Commerce.OpalTools.Models
{
    // Base/core fields common to all Commerce 14 promotion types (PromotionData)
    public class PromotionBaseDto
    {
        [Required]
        [Description("Name of the person to greet")]
        public string Name { get; set; } = default!;
        //[Required]
        [Description("Name of the person to greet")]
        public string? Description { get; set; }

        public string? StartDate { get; set; }  // UTC

        public string? EndDate { get; set; }    // UTC
        //[Required]
        //[Description("Name of the person to greet")]
        //public bool IsActive { get; set; } = true;
        //[Required]
        //[Description("Name of the person to greet")]
        //// Place the promotion under a Campaign (required)
        //public int? CampaignContentId { get; set; }
        //[Description("Name of the person to greet")]
        //public string? CampaignContentGuid { get; set; }
        //[Required]
        //[Description("Name of the person to greet")]

        public decimal DiscountPercentage { get; set; }
        //[Required]
        //[Description("Name of the person to greet")]
        //public bool DiscUseAmounts { get; set; }
        [Required]
        [Description("Name of the person to greet")]
        public string Currency { get; set; }
        [Required]
        [Description("Name of the person to greet")]
        public decimal OrderAmount { get; set; }
    }
    //public class Environment
    //{
    //    public string execution_mode { get; set; }
    //}
    public class Parameters
    {
        public CreatePromotionGenericDto promotiondata { get; set; }
    }
    public class GreetingParameters
    {
        [Required]
        [Description("Name of the person to greet")]
        public string Name { get; set; } = string.Empty;

        [Description("Language for greeting: english | spanish | french (defaults to random)")]
        public string? Language { get; set; }
    }
    public class CreatePromotionData
    {
        public CreatePromotionGenericDto parameters { get; set; }
    }
    public class UpdatePromotionData
    {
        public UpdatePromotionDto parameters { get; set; }
    }

    public class PromotionDataParams
    {
        public PromotionDto parameters { get; set; }
    }

    public class SetPromotionData
    {
        public SetPromotionDto parameters { get; set; }
    }
    // Create a promotion by Content Type Name (built-in or custom)
    public class CreatePromotionGenericDto : PromotionBaseDto
    {
        [Required]
        [Description("Name of the person to greet")]
        public string ContentTypeName { get; set; } = default!;

    }

    // Patch/update core fields and any type-specific properties by name
    public class UpdatePromotionDto : PromotionBaseDto
    {
        [Required]  
        [Description("promotion id")]
        public int? PromotionContentId { get; set; }
    }
    public class PromotionDto
    {
        [Required]
        [Description("promotion name")]
        public string Name { get; set; }
    }

    public class SetPromotionDto
    {
        [Required]
        [Description("promotion id")]
        public int? PromotionContentId { get; set; }
        [Required]
        [Description("Name of the person to greet")]
        public bool IsActive { get; set; } = true;
    }
}

