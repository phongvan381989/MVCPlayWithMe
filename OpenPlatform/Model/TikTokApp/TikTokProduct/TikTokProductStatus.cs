namespace MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokProduct
{
    /// <summary>
    /// TikTok Shop Product Status Constants
    /// </summary>
    public static class TikTokProductStatus
    {
        /// <summary>
        /// Product is in draft state (not published)
        /// </summary>
        public const string DRAFT = "DRAFT";

        /// <summary>
        /// Product is pending review/approval
        /// </summary>
        public const string PENDING = "PENDING";

        /// <summary>
        /// Product failed review/approval
        /// </summary>
        public const string FAILED = "FAILED";

        /// <summary>
        /// Product is active and live on the platform
        /// </summary>
        public const string ACTIVATE = "ACTIVATE";

        /// <summary>
        /// Product was deactivated by the seller
        /// </summary>
        public const string SELLER_DEACTIVATED = "SELLER_DEACTIVATED";

        /// <summary>
        /// Product was deactivated by the platform (violation)
        /// </summary>
        public const string PLATFORM_DEACTIVATED = "PLATFORM_DEACTIVATED";

        /// <summary>
        /// Product is frozen
        /// </summary>
        public const string FREEZE = "FREEZE";

        /// <summary>
        /// Product has been deleted
        /// </summary>
        public const string DELETED = "DELETED";

        /// <summary>
        /// Return all products regardless of status (for search filter)
        /// </summary>
        public const string ALL = "ALL";
    }

    /// <summary>
    /// TikTok Shop Product Audit Status Constants
    /// </summary>
    public static class TikTokProductAuditStatus
    {
        /// <summary>
        /// Product or edit is currently being audited
        /// </summary>
        public const string AUDITING = "AUDITING";

        /// <summary>
        /// Product or edit failed audit
        /// </summary>
        public const string FAILED = "FAILED";

        /// <summary>
        /// Product passed audit and is listed
        /// </summary>
        public const string APPROVED = "APPROVED";

        /// <summary>
        /// Product passed audit but not yet listed (pending prerequisites)
        /// </summary>
        public const string PRE_APPROVED = "PRE_APPROVED";

        /// <summary>
        /// Not applicable for audit (draft/frozen/deactivated state)
        /// </summary>
        public const string NONE = "NONE";
    }

    /// <summary>
    /// TikTok Shop Product Category Version Constants
    /// </summary>
    public static class TikTokProductCategoryVersion
    {
        /// <summary>
        /// 3-level category tree (most regions)
        /// </summary>
        public const string V1 = "v1";

        /// <summary>
        /// 7-level category tree (US region)
        /// </summary>
        public const string V2 = "v2";
    }

    /// <summary>
    /// TikTok Shop Product Listing Quality Tier Constants (US market only)
    /// </summary>
    public static class TikTokProductQualityTier
    {
        public const string POOR = "POOR";
        public const string FAIR = "FAIR";
        public const string GOOD = "GOOD";
    }

    /// <summary>
    /// TikTok Shop Product Listing Platform Constants
    /// </summary>
    public static class TikTokProductListingPlatform
    {
        public const string TIKTOK_SHOP = "TIKTOK_SHOP";
        public const string TOKOPEDIA = "TOKOPEDIA";
    }

    /// <summary>
    /// TikTok Shop Subscribe and Save (SNS) Filter Constants
    /// </summary>
    public static class TikTokProductSnsFilter
    {
        /// <summary>
        /// Product has SNS configured
        /// </summary>
        public const string CONFIGURED = "CONFIGURED";

        /// <summary>
        /// Product is eligible for SNS
        /// </summary>
        public const string ELIGIBLE = "ELIGIBLE";
    }

    /// <summary>
    /// Time range for fetching products by creation date
    /// </summary>
    public enum TikTokProductTimeRange
    {
        /// <summary>
        /// Products created in the last 1 day
        /// </summary>
        OneDay = 1,

        /// <summary>
        /// Products created in the last 7 days
        /// </summary>
        SevenDays = 7,

        /// <summary>
        /// Products created in the last 30 days
        /// </summary>
        ThirtyDays = 30
    }

    /// <summary>
    /// Query options for Get Product API
    /// Used to retrieve additional product information
    /// </summary>
    public static class TikTokProductQueryOptions
    {
        /// <summary>
        /// Returns the product detail URL with deep link to launch TikTok client
        /// </summary>
        public const string GET_PRODUCT_DETAIL_URL = "GET_PRODUCT_DETAIL_URL";
    }
}
