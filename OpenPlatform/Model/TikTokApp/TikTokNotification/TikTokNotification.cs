namespace MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokNotification
{
    /// <summary>
    /// TikTok Shop Webhook Notification
    /// Received when order status changes or other events occur
    /// </summary>
    public class TikTokNotification
    {
        /// <summary>
        /// Notification type
        /// 1 = Order Status Change
        /// 12 = Return Status Change
        /// </summary>
        public int type { get; set; }

        /// <summary>
        /// TikTok Shop notification ID (unique identifier for this notification)
        /// </summary>
        public string tts_notification_id { get; set; }

        /// <summary>
        /// Shop ID that received this notification
        /// </summary>
        public string shop_id { get; set; }

        /// <summary>
        /// Unix timestamp when notification was sent
        /// </summary>
        public long timestamp { get; set; }

        /// <summary>
        /// Notification data (structure depends on type)
        /// For type=1 (Order Status Change): TikTokOrderStatusPushData
        /// </summary>
        public TikTokOrderStatusPushData data { get; set; }
    }

    /// <summary>
    /// TikTok Shop Order Status Change Notification Data (type = 1)
    /// </summary>
    public class TikTokOrderStatusPushData
    {
        /// <summary>
        /// Whether the order is in ON_HOLD status
        /// </summary>
        public bool is_on_hold_order { get; set; }

        /// <summary>
        /// TikTok Shop order ID
        /// </summary>
        public string order_id { get; set; }

        /// <summary>
        /// Current order status
        /// Possible values:
        /// - UNPAID: Order placed, payment not completed
        /// - ON_HOLD: Order accepted, awaiting fulfillment
        /// - AWAITING_SHIPMENT: Ready to ship
        /// - AWAITING_COLLECTION: Waiting for carrier pickup
        /// - IN_TRANSIT: Package in delivery
        /// - DELIVERED: Package delivered
        /// - COMPLETED: Order completed
        /// - CANCELLED: Order cancelled
        /// </summary>
        public string order_status { get; set; }

        /// <summary>
        /// Unix timestamp when order status was updated
        /// </summary>
        public long update_time { get; set; }
    }

    /// <summary>
    /// TikTok Shop Return Status Constants
    /// All possible return/refund request statuses
    /// </summary>
    public static class TikTokReturnStatus
    {
        /// <summary>Waiting for buyer to ship the return item</summary>
        public const string AWAITING_BUYER_SHIP = "AWAITING_BUYER_SHIP";

        /// <summary>Buyer has shipped the return item</summary>
        public const string BUYER_SHIPPED_ITEM = "BUYER_SHIPPED_ITEM";

        /// <summary>Seller rejected the refund or return request</summary>
        public const string REFUND_OR_RETURN_REQUEST_REJECT = "REFUND_OR_RETURN_REQUEST_REJECT";

        /// <summary>Seller rejected receiving the package</summary>
        public const string REJECT_RECEIVE_PACKAGE = "REJECT_RECEIVE_PACKAGE";

        /// <summary>Replacement request was cancelled</summary>
        public const string REPLACEMENT_REQUEST_CANCEL = "REPLACEMENT_REQUEST_CANCEL";

        /// <summary>Replacement request completed</summary>
        public const string REPLACEMENT_REQUEST_COMPLETE = "REPLACEMENT_REQUEST_COMPLETE";

        /// <summary>Replacement request is pending</summary>
        public const string REPLACEMENT_REQUEST_PENDING = "REPLACEMENT_REQUEST_PENDING";

        /// <summary>Replacement request refund successful</summary>
        public const string REPLACEMENT_REQUEST_REFUND_SUCCESS = "REPLACEMENT_REQUEST_REFUND_SUCCESS";

        /// <summary>Replacement request was rejected</summary>
        public const string REPLACEMENT_REQUEST_REJECT = "REPLACEMENT_REQUEST_REJECT";

        /// <summary>Return or refund request was cancelled</summary>
        public const string RETURN_OR_REFUND_REQUEST_CANCEL = "RETURN_OR_REFUND_REQUEST_CANCEL";

        /// <summary>Return or refund request completed</summary>
        public const string RETURN_OR_REFUND_REQUEST_COMPLETE = "RETURN_OR_REFUND_REQUEST_COMPLETE";

        /// <summary>Return or refund request is pending</summary>
        public const string RETURN_OR_REFUND_REQUEST_PENDING = "RETURN_OR_REFUND_REQUEST_PENDING";

        /// <summary>Return or refund request successful</summary>
        public const string RETURN_OR_REFUND_REQUEST_SUCCESS = "RETURN_OR_REFUND_REQUEST_SUCCESS";
    }

    /// <summary>
    /// TikTok Shop Return Status Change Notification Data (type = 12)
    /// Webhook event: RETURN_STATUS_CHANGE
    /// Triggers when an order's return status changes
    /// </summary>
    public class TikTokReturnStatusPushData
    {
        /// <summary>
        /// TikTok Shop order ID
        /// </summary>
        public string order_id { get; set; }

        /// <summary>
        /// Return request ID (TikTok Shop generated)
        /// </summary>
        public string return_id { get; set; }

        /// <summary>
        /// Current return status
        /// Possible values may include:
        /// - PENDING: Return request created, awaiting seller approval
        /// - APPROVED: Seller approved return
        /// - REJECTED: Seller rejected return
        /// - PROCESSING: Return is being processed
        /// - COMPLETED: Return completed, refund issued
        /// - CANCELLED: Return request cancelled
        /// </summary>
        public string return_status { get; set; }

        /// <summary>
        /// Return reason provided by buyer
        /// </summary>
        public string return_reason { get; set; }

        /// <summary>
        /// Return type
        /// Possible values:
        /// - REFUND_ONLY: Refund without return
        /// - RETURN_REFUND: Return product and refund
        /// </summary>
        public string return_type { get; set; }

        /// <summary>
        /// Unix timestamp when return status was updated
        /// </summary>
        public long update_time { get; set; }
    }
}
