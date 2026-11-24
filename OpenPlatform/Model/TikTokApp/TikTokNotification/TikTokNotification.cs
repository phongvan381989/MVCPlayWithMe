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
}
