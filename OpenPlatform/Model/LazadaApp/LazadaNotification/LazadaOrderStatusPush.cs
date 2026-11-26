using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MVCPlayWithMe.OpenPlatform.Model.LazadaApp.LazadaNotification
{
    public class LazadaOrderStatusPush
    {
        // #Order status
        public string order_status { get; set; }

        // Is trade_order_id mapping to order_id ?     Yes
        public string trade_order_id { get; set; }

        // #timestamp of the order status update
        //update time (seconds)
        public long status_update_time { get; set; }

        // What is a sub-order id ?  Use trade order id to query the api.
        public string trade_order_line_id { get; set; }
    }

    /// <summary>
    /// Lazada Reverse Order Status Constants
    /// All possible reverse (return/refund) order statuses
    /// Grouped by reverse type: CANCEL, RTM, RTW, ONLY_REFUND
    /// </summary>
    public static class LazadaReverseStatus
    {
        // CANCEL - Buyer Cancellation Trade Order
        /// <summary>Cancellation Initiated - Request is being processed</summary>
        public const string CANCEL_INIT = "CANCEL_INIT";

        /// <summary>Cancellation Approved - Refund has been issued by seller</summary>
        public const string CANCEL_SUCCESS = "CANCEL_SUCCESS";

        /// <summary>Cancellation Refund Issued - Return request cancelled as another solution applied</summary>
        public const string CANCEL_REFUND_ISSUED = "CANCEL_REFUND_ISSUED";

        // RTM - Return to Merchant
        /// <summary>Return Initiated - Request is being processed</summary>
        public const string RTM_INIT = "RTM_INIT";

        /// <summary>Return Request Cancelled - Automatically cancelled</summary>
        public const string RTM_CANCELED = "RTM_CANCELED";

        /// <summary>Return Collected - Team picked up return item, on the way to warehouse</summary>
        public const string RTM_SHIPPING_BACK = "RTM_SHIPPING_BACK";

        /// <summary>Return Processing - Item received at seller, being prepared for inspection</summary>
        public const string RTM_RECEIVE_ITEM = "RTM_RECEIVE_ITEM";

        // RTW - Return to Lazada Warehouse
        /// <summary>Return Initiated - Request is being processed</summary>
        public const string RTW_INIT = "RTW_INIT";

        /// <summary>Return Request Cancelled - Automatically cancelled</summary>
        public const string RTW_CANCELED = "RTW_CANCELED";

        /// <summary>Return Collected - Team picked up return item, on the way to warehouse (MIX-RETURN)</summary>
        public const string RTW_SHIPPING_BACK = "RTW_SHIPPING_BACK";

        /// <summary>Return Processed - Return goods did not pass inspection (MIX-RETURN)</summary>
        public const string RTW_REJECT = "RTW_REJECT";

        /// <summary>Return Processed - Refund is on the way (MIX-RETURN)</summary>
        public const string RTW_REFUND_PENDING = "RTW_REFUND_PENDING";

        // ONLY_REFUND - Buyer initiated refund for Fresh Food or Redmart type orders
        /// <summary>Refund Initiated - Request is being processed</summary>
        public const string REFUND_INIT = "REFUND_INIT";

        /// <summary>Refund Approved - Refund approved by customer support team</summary>
        public const string REFUND_PENDING = "REFUND_PENDING";

        /// <summary>Refund Issued - Refund has been issued</summary>
        public const string REFUND_SUCCESS = "REFUND_SUCCESS";

        /// <summary>Refund Rejected - Refund rejected by customer support team</summary>
        public const string REFUND_REJECTED = "REFUND_REJECTED";
    }

    /// <summary>
    /// Lazada Reverse Order (Return/Refund) Notification Data
    /// Webhook event for reverse order status changes
    /// </summary>
    public class LazadaReverseOrderPush
    {
        /// <summary>
        /// Reverse order ID (return/refund request ID)
        /// </summary>
        public long reverse_order_id { get; set; }

        /// <summary>
        /// Current reverse order status
        /// See LazadaReverseStatus constants for possible values
        /// </summary>
        public string reverse_status { get; set; }

        /// <summary>
        /// Original trade order ID
        /// </summary>
        public long trade_order_id { get; set; }

        /// <summary>
        /// Extra parameters (may contain additional data)
        /// </summary>
        public object extraParams { get; set; }

        /// <summary>
        /// Original order line item ID
        /// </summary>
        public long trade_order_line_id { get; set; }

        /// <summary>
        /// Buyer ID
        /// </summary>
        public long buyer_id { get; set; }

        /// <summary>
        /// Seller ID
        /// </summary>
        public long seller_id { get; set; }

        /// <summary>
        /// Reverse order line item ID
        /// </summary>
        public long reverse_order_line_id { get; set; }

        /// <summary>
        /// Unix timestamp when reverse order status was updated (seconds)
        /// </summary>
        public long status_update_time { get; set; }
    }
}