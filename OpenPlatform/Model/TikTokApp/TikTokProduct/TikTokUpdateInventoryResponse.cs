using System.Collections.Generic;

namespace MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokProduct
{
    /// <summary>
    /// TikTok Shop Update Inventory Response
    /// API: POST /product/202309/products/{product_id}/inventory/update
    /// Returns standard response structure with error details if any
    /// </summary>
    public class TikTokUpdateInventoryResponse : TikTokCommonResponse
    {
        /// <summary>
        /// Response data containing error information if update failed
        /// </summary>
        public TikTokUpdateInventoryData data { get; set; }

        /// <summary>
        /// Check if the update was successful
        /// </summary>
        /// <returns>True if code == 0 (success)</returns>
        public bool IsSuccess()
        {
            return code == 0;
        }

        /// <summary>
        /// Check if there are any errors in the response
        /// </summary>
        /// <returns>True if data.errors is not null and has items</returns>
        public bool HasErrors()
        {
            return data != null && data.errors != null && data.errors.Count > 0;
        }
    }

    /// <summary>
    /// Update inventory response data
    /// </summary>
    public class TikTokUpdateInventoryData
    {
        /// <summary>
        /// List of errors that occurred during update
        /// </summary>
        public List<TikTokUpdateInventoryError> errors { get; set; }
    }

    /// <summary>
    /// Error information for inventory update
    /// </summary>
    public class TikTokUpdateInventoryError
    {
        /// <summary>
        /// Main error code
        /// </summary>
        public int code { get; set; }

        /// <summary>
        /// Main error message
        /// </summary>
        public string message { get; set; }

        /// <summary>
        /// Details of the main error
        /// </summary>
        public TikTokUpdateInventoryErrorDetail detail { get; set; }
    }

    /// <summary>
    /// Detailed error information
    /// </summary>
    public class TikTokUpdateInventoryErrorDetail
    {
        /// <summary>
        /// SKU ID where the error occurred
        /// </summary>
        public string sku_id { get; set; }

        /// <summary>
        /// List of secondary errors or issues related to the main error
        /// </summary>
        public List<TikTokUpdateInventoryExtraError> extra_errors { get; set; }
    }

    /// <summary>
    /// Extra error information (warehouse-specific errors)
    /// </summary>
    public class TikTokUpdateInventoryExtraError
    {
        /// <summary>
        /// Error code
        /// </summary>
        public int code { get; set; }

        /// <summary>
        /// Error message
        /// </summary>
        public string message { get; set; }

        /// <summary>
        /// Warehouse ID where the error occurred
        /// </summary>
        public string warehouse_id { get; set; }
    }
}
