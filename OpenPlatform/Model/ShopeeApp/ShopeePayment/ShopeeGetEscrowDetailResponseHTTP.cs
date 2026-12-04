using System.Collections.Generic;

namespace MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeePayment
{
    // Tài liệu: v2.payment.get_escrow_detail. Trường Shopee không trả về sẽ giữ giá trị mặc định (0 / null)
    public class ShopeeGetEscrowDetailResponseHTTP : CommonResponseHTTP
    {
        public ShopeeEscrowDetail response { get; set; }
    }

    public class ShopeeEscrowDetail
    {
        public string order_sn { get; set; }

        public string buyer_user_name { get; set; }

        public List<string> return_order_sn_list { get; set; }

        public ShopeeEscrowOrderIncome order_income { get; set; }

        public ShopeeEscrowBuyerPaymentInfo buyer_payment_info { get; set; }
    }

    public class ShopeeEscrowOrderIncome
    {
        // Số tiền người bán dự kiến nhận, có thể thay đổi trước khi đơn hoàn thành
        public decimal escrow_amount { get; set; }

        // Tổng tiền người mua trả tại thời điểm đặt hàng
        public decimal buyer_total_amount { get; set; }

        public decimal order_original_price { get; set; }

        public decimal original_price { get; set; }

        public decimal order_discounted_price { get; set; }

        public decimal order_selling_price { get; set; }

        public decimal order_seller_discount { get; set; }

        public decimal bcrs_deposit { get; set; }

        public decimal seller_discount { get; set; }

        public decimal shopee_discount { get; set; }

        // Voucher do người bán chịu
        public decimal voucher_from_seller { get; set; }

        // Voucher do Shopee chịu
        public decimal voucher_from_shopee { get; set; }

        public decimal voucher_from_external_party { get; set; }

        // Tiền được trừ do người mua dùng Shopee Xu
        public decimal coins { get; set; }

        // Phí vận chuyển người mua trả
        public decimal buyer_paid_shipping_fee { get; set; }

        public decimal buyer_transaction_fee { get; set; }

        public decimal cross_border_tax { get; set; }

        public decimal payment_promotion { get; set; }

        // Phí cố định Shopee thu
        public decimal commission_fee { get; set; }

        // Phí dịch vụ Shopee thu
        public decimal service_fee { get; set; }

        // Phí giao dịch người bán trả
        public decimal seller_transaction_fee { get; set; }

        public decimal seller_lost_compensation { get; set; }

        public decimal seller_coin_cash_back { get; set; }

        public decimal escrow_tax { get; set; }

        public decimal estimated_shipping_fee { get; set; }

        // Phí vận chuyển người bán phải chịu sau điều chỉnh, có thể âm hoặc dương
        public decimal final_shipping_fee { get; set; }

        // Phí vận chuyển thực tế
        public decimal actual_shipping_fee { get; set; }

        public decimal shipping_fee_sst { get; set; }

        public int order_chargeable_weight { get; set; }

        // Shopee trợ giá phí vận chuyển
        public decimal shopee_shipping_rebate { get; set; }

        public decimal shipping_fee_discount_from_3pl { get; set; }

        public decimal seller_shipping_discount { get; set; }

        public List<string> seller_voucher_code { get; set; }

        public decimal drc_adjustable_refund { get; set; }

        public decimal cost_of_goods_sold { get; set; }

        public decimal original_cost_of_goods_sold { get; set; }

        public decimal original_shopee_discount { get; set; }

        // Số tiền hoàn khi trả hàng một phần
        public decimal seller_return_refund { get; set; }

        public List<ShopeeEscrowItem> items { get; set; }

        public decimal escrow_amount_pri { get; set; }

        public decimal buyer_total_amount_pri { get; set; }

        public decimal original_price_pri { get; set; }

        public decimal seller_return_refund_pri { get; set; }

        public decimal commission_fee_pri { get; set; }

        public decimal service_fee_pri { get; set; }

        public decimal drc_adjustable_refund_pri { get; set; }

        public string pri_currency { get; set; }

        public string aff_currency { get; set; }

        public decimal exchange_rate { get; set; }

        public decimal reverse_shipping_fee { get; set; }

        public decimal reverse_shipping_fee_sst { get; set; }

        public decimal final_product_protection { get; set; }

        public decimal credit_card_promotion { get; set; }

        public decimal credit_card_transaction_fee { get; set; }

        public decimal final_product_vat_tax { get; set; }

        public decimal final_shipping_vat_tax { get; set; }

        public decimal campaign_fee { get; set; }

        public decimal sip_subsidy { get; set; }

        public decimal sip_subsidy_pri { get; set; }

        public decimal rsf_seller_protection_fee_claim_amount { get; set; }

        public decimal shipping_seller_protection_fee_amount { get; set; }

        public decimal final_escrow_product_gst { get; set; }

        public decimal final_escrow_shipping_gst { get; set; }

        public decimal delivery_seller_protection_fee_premium_amount { get; set; }

        // Các khoản điều chỉnh của đơn, không trả về nếu đơn không có điều chỉnh
        public List<ShopeeEscrowOrderAdjustment> order_adjustment { get; set; }

        public decimal total_adjustment_amount { get; set; }

        // Thực nhận sau khi trừ các khoản điều chỉnh
        public decimal escrow_amount_after_adjustment { get; set; }

        // Phí hoa hồng tiếp thị liên kết
        public decimal order_ams_commission_fee { get; set; }

        public string buyer_payment_method { get; set; }

        public string instalment_plan { get; set; }

        public decimal sales_tax_on_lvg { get; set; }

        public decimal final_return_to_seller_shipping_fee { get; set; }

        public decimal withholding_tax { get; set; }

        public decimal overseas_return_service_fee { get; set; }

        public decimal prorated_coins_value_offset_return_items { get; set; }

        public decimal prorated_shopee_voucher_offset_return_items { get; set; }

        public decimal prorated_seller_voucher_offset_return_items { get; set; }

        public decimal prorated_payment_channel_promo_bank_offset_return_items { get; set; }

        public decimal prorated_payment_channel_promo_shopee_offset_return_items { get; set; }

        public decimal fsf_seller_protection_fee_claim_amount { get; set; }

        public decimal vat_on_imported_goods { get; set; }

        public List<ShopeeEscrowTenureInfo> tenure_info_list { get; set; }

        // Thuế GTGT sàn khấu trừ (VN)
        public decimal withholding_vat_tax { get; set; }

        // Thuế TNCN sàn khấu trừ (VN)
        public decimal withholding_pit_tax { get; set; }

        // Thuế TNDN sàn khấu trừ (VN)
        public decimal withholding_cit_tax { get; set; }

        public string tax_registration_code { get; set; }

        // Phí xử lý đơn hàng
        public decimal seller_order_processing_fee { get; set; }

        public decimal buyer_paid_packaging_fee { get; set; }

        public decimal trade_in_bonus_by_seller { get; set; }

        public decimal fbs_fee { get; set; }

        public decimal net_commission_fee { get; set; }

        public decimal net_service_fee { get; set; }

        public List<ShopeeEscrowNetCommissionFeeInfo> net_commission_fee_info_list { get; set; }

        public List<ShopeeEscrowNetServiceFeeInfo> net_service_fee_info_list { get; set; }

        public decimal sspl_fee { get; set; }

        public ShopeeEscrowSellerProductRebate seller_product_rebate { get; set; }

        public decimal pix_discount { get; set; }

        public decimal prorated_pix_discount_offset_return_items { get; set; }

        public decimal ads_escrow_top_up_fee_or_technical_support_fee { get; set; }

        public decimal th_import_duty { get; set; }

        public decimal remaining_voucher { get; set; }

        public decimal pay_per_sale { get; set; }

        // Có trong response thực tế, tài liệu không liệt kê
        public decimal actual_installation_fee { get; set; }

        public decimal buyer_paid_extended_warranty { get; set; }

        public decimal escrow_import_tax { get; set; }

        public decimal installation_fee_paid_by_buyer { get; set; }

        public decimal lff_seller_protection_fee_amount { get; set; }

        public decimal return_handling_fee { get; set; }

        public decimal return_to_seller_shipping_fee_sst { get; set; }
    }

    public class ShopeeEscrowItem
    {
        public long item_id { get; set; }

        public string item_name { get; set; }

        public string item_sku { get; set; }

        public long model_id { get; set; }

        public string model_name { get; set; }

        public string model_sku { get; set; }

        public long line_item_id { get; set; }

        public decimal original_price { get; set; }

        public decimal original_price_pri { get; set; }

        public decimal selling_price { get; set; }

        public decimal discounted_price { get; set; }

        public decimal bcrs_deposit { get; set; }

        public decimal seller_discount { get; set; }

        public decimal shopee_discount { get; set; }

        public decimal discount_from_coin { get; set; }

        public decimal discount_from_voucher_shopee { get; set; }

        public decimal discount_from_voucher_seller { get; set; }

        public string activity_type { get; set; }

        public long activity_id { get; set; }

        public bool is_main_item { get; set; }

        public int quantity_purchased { get; set; }

        public bool is_b2c_shop_item { get; set; }

        public decimal ams_commission_fee { get; set; }

        public bool is_kit { get; set; }

        public ShopeeEscrowKitItem kit_items { get; set; }

        public List<ShopeeEscrowPromotion> promotion_list { get; set; }

        // Có trong response thực tế, tài liệu không liệt kê
        public decimal buyer_paid_extended_warranty { get; set; }

        public decimal installation_fee_paid_by_buyer { get; set; }

        public decimal seller_order_processing_fee { get; set; }
    }

    public class ShopeeEscrowKitItem
    {
        public long original_product_id { get; set; }

        public long original_model_id { get; set; }

        public decimal total_qty { get; set; }

        public decimal original_price { get; set; }

        public decimal proportional_price { get; set; }
    }

    public class ShopeeEscrowPromotion
    {
        public string promotion_type { get; set; }

        public long promotion_id { get; set; }
    }

    public class ShopeeEscrowOrderAdjustment
    {
        public decimal amount { get; set; }

        // Unix timestamp (giây)
        public long date { get; set; }

        public string currency { get; set; }

        public string adjustment_reason { get; set; }
    }

    public class ShopeeEscrowTenureInfo
    {
        public string payment_channel_name { get; set; }

        public string instalment_plan { get; set; }
    }

    public class ShopeeEscrowNetCommissionFeeInfo
    {
        public long rule_id { get; set; }

        public decimal fee_amount { get; set; }

        public string rule_display_name { get; set; }
    }

    public class ShopeeEscrowNetServiceFeeInfo
    {
        public long rule_id { get; set; }

        public decimal fee_amount { get; set; }

        public string rule_display_name { get; set; }

        public string category { get; set; }
    }

    public class ShopeeEscrowSellerProductRebate
    {
        public decimal amount { get; set; }

        public decimal commission_fee_offset { get; set; }

        public decimal service_fee_offset { get; set; }
    }

    public class ShopeeEscrowBuyerPaymentInfo
    {
        public string buyer_payment_method { get; set; }

        public decimal buyer_service_fee { get; set; }

        public decimal buyer_tax_amount { get; set; }

        // Tổng tiền người mua trả tại thời điểm đặt hàng
        public decimal buyer_total_amount { get; set; }

        public decimal shopeevip_subtotal { get; set; }

        public decimal credit_card_promotion { get; set; }

        public decimal icms_tax_amount { get; set; }

        public decimal import_tax_amount { get; set; }

        public decimal initial_buyer_txn_fee { get; set; }

        public decimal insurance_premium { get; set; }

        public decimal iof_tax_amount { get; set; }

        public bool is_paid_by_credit_card { get; set; }

        public decimal merchant_subtotal { get; set; }

        public decimal seller_voucher { get; set; }

        public decimal shipping_fee { get; set; }

        public decimal shipping_fee_sst_amount { get; set; }

        public decimal shopee_voucher { get; set; }

        public decimal shopee_coins_redeemed { get; set; }

        public decimal buyer_paid_packaging_fee { get; set; }

        public decimal trade_in_bonus { get; set; }

        public decimal bulky_handling_fee { get; set; }

        public decimal discount_pix { get; set; }

        public decimal bcrs_deposit { get; set; }

        public decimal ads_voucher_discount { get; set; }

        public decimal buyer_instant_fee { get; set; }

        // Có trong response thực tế, tài liệu không liệt kê
        public decimal buyer_paid_extended_warranty { get; set; }

        public decimal buyer_paid_installation_fee { get; set; }

        public decimal footwear_tax { get; set; }

        public decimal import_duty_and_excise_tax { get; set; }

        public decimal import_processing_charge { get; set; }

        public decimal lvg_sales_tax_adjustment { get; set; }

        public decimal total_tax_and_fees_amount { get; set; }

        public decimal trade_in_discount { get; set; }

        public decimal vat { get; set; }
    }
}
