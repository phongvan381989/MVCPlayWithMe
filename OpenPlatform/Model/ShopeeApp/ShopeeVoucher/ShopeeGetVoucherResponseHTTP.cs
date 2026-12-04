using System.Collections.Generic;

namespace MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeeVoucher
{
    public class ShopeeGetVoucherResponseHTTP : CommonResponseHTTP
    {
        public ShopeeVoucherDetail response { get; set; }
    }

    public class ShopeeVoucherDetail
    {
        public long voucher_id { get; set; }

        public string voucher_code { get; set; }

        public string voucher_name { get; set; }

        // 1: shop voucher, 2: product voucher
        public int voucher_type { get; set; }

        // 1: fix_amount, 2: discount_percentage, 3: coin_cashback
        public int reward_type { get; set; }

        // Tổng số lượt được dùng
        public int usage_quantity { get; set; }

        // Số lượt đã dùng
        public int current_usage { get; set; }

        // Unix timestamp (giây)
        public long start_time { get; set; }

        // Unix timestamp (giây)
        public long end_time { get; set; }

        // Voucher do Shopee tạo
        public bool is_admin { get; set; }

        // 0: normal, 1: welcome, 2: referral, 3: shop_follow, 4: shop_game, 5: free_gift, 6: membership, 7: Ads
        public int voucher_purpose { get; set; }

        // 1: display_all, 2: order page, 3: feed, 4: live streaming. Rỗng: ẩn
        public List<int> display_channel_list { get; set; }

        public decimal min_basket_price { get; set; }

        // Chỉ trả về với voucher giảm theo % hoặc hoàn xu, -1 nếu không có
        public int percentage { get; set; } = -1;

        // Chỉ trả về với voucher giảm theo % hoặc hoàn xu, -1 nếu không có
        public decimal max_price { get; set; } = -1;

        // Chỉ trả về với voucher giảm số tiền cố định, -1 nếu không có
        public decimal discount_amount { get; set; } = -1;

        // 1: review, 2: approved, 3: reject. Chỉ trả về khi tham gia CMT campaign, -1 nếu không có
        public int cmt_voucher_status { get; set; } = -1;

        // Chỉ trả về với product voucher
        public List<long> item_id_list { get; set; }

        // Unix timestamp (giây) bắt đầu hiển thị trên trang shop
        public long display_start_time { get; set; }

        // 1: new user, 2: repeat buyer (1 đơn), 3: repeat buyer (2 đơn), -1 nếu không có
        public int target_voucher { get; set; } = -1;

        // 1: shop, 2: product, 3: new buyer, 4: repeat buyer, 5: private, 6: live, 7: video,
        // 8: campaign, 9: follow prize, 10: membership, 11: game prize, 12: sample. -1 nếu không có
        public int usecase { get; set; } = -1;
    }
}
