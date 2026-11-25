namespace MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokProduct
{
    /// <summary>
    /// TikTok Shop Update Price Response
    /// API: POST /product/202309/products/{product_id}/prices/update
    /// Returns standard response structure
    /// </summary>
    public class TikTokUpdatePriceResponse : TikTokCommonResponse
    {
        /// <summary>
        /// Response data - always empty for Update Price API
        /// TikTok documentation: "The data response field is always empty as there is no additional response data"
        /// </summary>
        public object data { get; set; }

        /// <summary>
        /// Check if the update was successful
        /// </summary>
        /// <returns>True if code == 0 (success)</returns>
        public bool IsSuccess()
        {
            return code == 0;
        }
    }
}
