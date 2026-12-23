using Google.Protobuf.WellKnownTypes;
using MVCPlayWithMe.General;
using MVCPlayWithMe.Models;
using MVCPlayWithMe.Models.Order;
using MVCPlayWithMe.OpenPlatform.Model.LazadaApp.LazadaOrder;
using MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeeOrder;
using MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeePayment;
using MVCPlayWithMe.OpenPlatform.Model.TikiApp.Order;
using MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Web;

namespace MVCPlayWithMe.OpenPlatform.Model
{
    /// <summary>
    /// Thông tin order
    /// </summary>
    public class CommonOrder
    {
        /// <summary>
        /// Tên sàn thương mại điện tử
        /// </summary>
        public string ecommerceName { get; set; }

        /// <summary>
        /// id đơn hàng
        /// </summary>
        public long id { get; set; }

        /// <summary>
        /// Mã đơn hàng
        /// </summary>
        public string code { get; set; }

        public Boolean isBooking { get; set; }

        // Mã booking, có trên Shopee
        public string bookingCode { get; set; }

        // Mã vận đơn của booking
        public string bookingShipCode { get; set; }

        // Trạng thái booking
        public string bookingStatus { get; set; }

        // Trạng thái đã có đơn match với booking
        public string matchStatus { get; set; }

        /// <summary>
        /// Mã vận đơn
        /// </summary>
        public string shipCode { get; set; }

        /// <summary>
        /// complete	The status where the order is in the process to customer hands
        /// </summary>
        public string status { get; set; }

        // true: Nếu là đơn hỏa tốc, ngược lại false. Hỏa tốc theo phong cách SHOPEE
        public Boolean isExpress { get; set; }

        // Tin nhắn của khách
        public string messageToSeller { get; set; }

        public List<long> listQuantity { get; set; }

        // Trạng thái:
        //"Đã Đóng", "Đã Hoàn", "Giữ Chỗ", "Hủy Giữ Chỗ", hoặc trống
        public string orderStatusInWarehouse { get; set; }

        /// <summary>
        /// Danh sách item id và model id tương ứng,
        /// Shopee trả về model id = 0 nếu item không có model
        /// Tiki set mặc định model id = -1
        /// </summary>
        [JsonConverter(typeof(LongListToStringListConverter))]
        public List<long> listItemId { get; set; }
        [JsonConverter(typeof(LongListToStringListConverter))]
        public List<long> listModelId { get; set; }

        // Tiki có thông tin super id
        public List<int> listItemSuperId { get; set; }

        /// <summary>
        /// Danh sách item name và model name tương ứng
        /// Không có model ta lấy tên theo item name
        /// </summary>
        public List<string> listItemName { get; set; } // Tên của item
        public List<string> listModelName { get; set; } // Tên của model

        // Giá gốc của sản phẩm theo model_original_price Shopee
        public List<float> list_model_original_price { get; set; }

        // Giá bán thực tế sau chiết khấu theo model_discounted_price
        public List<float> list_model_discounted_price { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public List<List<Mapping>> listMapping { get; set; }

        /// <summary>
        /// 2020-08-10 18:50:17	When the order is created
        /// </summary>
        public DateTime created_at { get; set; }

        // SHOPEE:
        //Return by default.Timestamp that indicates the last time that there was a change in value of order,
        //such as order status changed from 'Paid' to 'Completed'.
        public DateTime update_time { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public List<string> listThumbnail { get; set; }

        public CommonOrder()
        {
            ecommerceName = "";
            id = -1;
            code = string.Empty;
            status = string.Empty;
            messageToSeller = string.Empty;
            isExpress = false;
            listItemId = new List<long>();
            listModelId = new List<long>();
            created_at = new DateTime();
            listThumbnail = new List<string>();
            listQuantity = new List<long>();

            listItemName = new List<string>();
            listModelName = new List<string>();
            listMapping = new List<List<Mapping>>();

            list_model_discounted_price = new List<float>();
            list_model_original_price = new List<float>();
        }

        /// <summary>
        /// </summary>
        /// <param name="order"></param>
        public CommonOrder(TikiOrder order)
        {
            ecommerceName = Common.eTiki;

            id = order.id;
            code = order.code;
            shipCode = order.shipCode ?? string.Empty;
            isBooking = false;
            status = order.status;
            messageToSeller = string.Empty;
            isExpress = false;
            listItemId = new List<long>();
            listModelId = new List<long>();
            listItemSuperId = new List<int>();
            listThumbnail = new List<string>();
            listQuantity = new List<long>();

            listItemName = new List<string>();
            listModelName = new List<string>();
            listMapping = new List<List<Mapping>>();

            list_model_discounted_price = new List<float>();
            list_model_original_price = new List<float>();

            foreach (TikiOrderItemV2 e in order.items)
            {
                listItemId.Add(e.product.id);
                listItemSuperId.Add(e.product.super_id);
                listModelId.Add(-1);
                listQuantity.Add(e.qty);
                listThumbnail.Add(e.product.thumbnail);
                listItemName.Add(e.product.name);
                listModelName.Add("");

                list_model_discounted_price.Add((float)e.invoice.price);
                list_model_original_price.Add((float)e.price);
            }
            created_at = order.created_at;
            update_time = order.updated_at;
        }

        /// <summary>
        /// </summary>
        /// <param name="order"></param>
        public CommonOrder(ShopeeOrderDetail order)
        {
            ecommerceName = Common.eShopee;

            id = -1;
            code = order.order_sn;
            isBooking = false;
            bookingCode = order.booking_sn;
            // Lấy mã vận đơn
            shipCode = order.shipCode ?? string.Empty;
            status = order.order_status;
            messageToSeller = order.message_to_seller;

            isExpress = CommonOpenPlatform.IsShopeeExpress(order.checkout_shipping_carrier);
            created_at = Common.GetDateFromTimestamp(order.create_time);
            update_time = Common.GetDateFromTimestamp(order.update_time);

            listItemId = new List<long>();
            listModelId = new List<long>();
            listThumbnail = new List<string>();
            listQuantity = new List<long>();

            listItemName = new List<string>();
            listModelName = new List<string>();
            listMapping = new List<List<Mapping>>();

            list_model_discounted_price = new List<float>();
            list_model_original_price = new List<float>();

            foreach (ShopeeGetOrderDetailItem e in order.item_list)
            {
                listItemId.Add(e.item_id);
                listModelId.Add(e.model_id);
                listThumbnail.Add(e.image_info.image_url);
                listQuantity.Add(e.model_quantity_purchased);

                listItemName.Add(e.item_name);
                listModelName.Add(e.model_name);

                list_model_discounted_price.Add(e.model_discounted_price);
                list_model_original_price.Add(e.model_original_price);
            }
        }

        // ShopeeEscrowDetail chứa chi tiết thông tin thanh toán của đơn hàng, phục vụ xuất hóa đơn
        public CommonOrder(ShopeeEscrowDetail order)
        {
            ecommerceName = Common.eShopee;

            id = -1;
            code = order.order_sn;
            isBooking = false;
            //bookingCode = string.Empty;
            // Lấy mã vận đơn
            //shipCode = string.Empty;
            //status = order.order_status;
            //messageToSeller = order.message_to_seller;

            //isExpress = CommonOpenPlatform.IsShopeeExpress(order.checkout_shipping_carrier);
            //created_at = Common.GetDateFromTimestamp(order.create_time);
            //update_time = Common.GetDateFromTimestamp(order.update_time);

            listItemId = new List<long>();
            listModelId = new List<long>();
            listThumbnail = new List<string>();
            listQuantity = new List<long>();

            listItemName = new List<string>();
            listModelName = new List<string>();
            listMapping = new List<List<Mapping>>();

            list_model_discounted_price = new List<float>();
            list_model_original_price = new List<float>();

            foreach (var e in order.order_income.items)
            {
                listItemId.Add(e.item_id);
                listModelId.Add(e.model_id);
                //listThumbnail.Add(e.image_info.image_url);
                listQuantity.Add(e.quantity_purchased);

                listItemName.Add(e.item_name);
                listModelName.Add(e.model_name);

                list_model_discounted_price.Add((float)((e.discounted_price - e.discount_from_voucher_seller) / e.quantity_purchased));
                list_model_original_price.Add((float)(e.original_price / e.quantity_purchased));
            }
        }

        public void SetShopeeEscrowDetail(ShopeeEscrowDetail order)
        {
            if (order == null)
            {
                return;
            }
            foreach (var e in order.order_income.items)
            {
                int index = listItemId.FindIndex(x => x == e.item_id);
                if (index >= 0)
                {
                    list_model_discounted_price[index] = list_model_discounted_price[index] -(float)((e.discount_from_voucher_seller / e.quantity_purchased));
                }
            }
        }

        // Đơn hàng đặc biệt vì không có mã đơn hàng, chứa dữ liệu của booking, và danh sách sản phẩm
        public CommonOrder(ShopeeBookingDetail booking)
        {
            ecommerceName = Common.eShopee;

            code = booking.order_sn;
            isBooking = true;
            bookingCode = booking.booking_sn;
            bookingStatus = booking.booking_status;
            bookingShipCode = booking.shipCode ?? string.Empty;
            matchStatus = booking.match_status;

            created_at = Common.GetDateFromTimestamp(booking.create_time);
            update_time = Common.GetDateFromTimestamp(booking.update_time);

            listItemId = new List<long>();
            listModelId = new List<long>();
            listThumbnail = new List<string>();
            listQuantity = new List<long>();

            listItemName = new List<string>();
            listModelName = new List<string>();
            listMapping = new List<List<Mapping>>();

            list_model_discounted_price = new List<float>();
            list_model_original_price = new List<float>();


            foreach (ShopeeGetBookingDetailItem e in booking.item_list)
            {
                listItemId.Add(e.item_id);
                listModelId.Add(e.model_id);
                listThumbnail.Add(e.image_info.image_url);
                listQuantity.Add(e.model_quantity_purchased);

                listItemName.Add(e.item_name);
                listModelName.Add(e.model_name);
            }
        }

        public CommonOrder(LazadaOrder order)
        {
            ecommerceName = Common.eLazada;

            id = -1;
            isBooking = false;
            code = order.order_id.ToString();
            shipCode = order.orderItems[0].tracking_code ?? string.Empty;
            if (order.statuses != null && order.statuses.Count != 0)
            {
                status = order.statuses[0];
            }
            messageToSeller = order.buyer_note;
            isExpress = false;
            if (!string.IsNullOrEmpty(order.created_at))
            {
                created_at = Common.LazadaParseCustomDateTime(order.created_at);
            }

            listItemId = new List<long>();
            listModelId = new List<long>();
            listItemSuperId = new List<int>();
            listThumbnail = new List<string>();
            listQuantity = new List<long>();

            listItemName = new List<string>();
            listModelName = new List<string>();
            listMapping = new List<List<Mapping>>();

            list_model_discounted_price = new List<float>();
            list_model_original_price = new List<float>();

            long itemId, modelId;
            Boolean isExist;
            int index = 0;
            foreach (var e in order.orderItems)
            {
                isExist = false;
                // Nếu item đã tồn tại ta tăng số lượng. Vì lazada liệt kê lại
                itemId = Common.ConvertStringToInt64(e.product_id);
                modelId = Common.ConvertStringToInt64(e.sku_id);
                for(int i = 0; i < listItemId.Count();i++)
                {
                    if(listItemId[i] == itemId && listModelId[i] == modelId)
                    {
                        isExist = true;
                        index = i;
                        break;
                    }
                }
                if (isExist)
                {
                    listQuantity[index] = listQuantity[index] + 1;
                }
                else
                {
                    listItemId.Add(itemId);
                    listModelId.Add(modelId);
                    listThumbnail.Add(e.product_main_image);
                    listQuantity.Add(1);

                    listItemName.Add(e.name);
                    listModelName.Add(e.GetVariationName());

                    list_model_discounted_price.Add(e.item_price);// Cần check lại
                    list_model_original_price.Add(e.paid_price);
                }
            }
        }

        public CommonOrder(TikTokOrder order)
        {
            ecommerceName = Common.eTikTok;
            id = -1;
            code = order.id;
            shipCode = order.tracking_number ?? string.Empty;
            status = order.status;
            messageToSeller = order.buyer_message;
            isExpress = false;
            created_at = Common.GetDateFromTimestamp(order.create_time);
            update_time = Common.GetDateFromTimestamp(order.update_time);
            listItemId = new List<long>();
            listModelId = new List<long>();
            listThumbnail = new List<string>();
            listQuantity = new List<long>();
            listItemName = new List<string>();
            listModelName = new List<string>();
            listMapping = new List<List<Mapping>>();
            list_model_discounted_price = new List<float>();
            list_model_original_price = new List<float>();

            foreach (TikTokOrderLineItem e in order.line_items)
            {
                // Gộp sản phẩm giống nhau, vì TikTok trả về nhiều dòng cho cùng 1 sản phẩm
                long itemId = Common.ConvertStringToInt64(e.product_id);
                long modelId = Common.ConvertStringToInt64(e.sku_id);
                // Check xem sản phẩm đã tồn tại chưa, nếu rồi thì tăng số lượng +1
                bool isExist = false;
                int index = -1;
                for (int i = 0; i < listItemId.Count; i++)
                {
                    if (listItemId[i] == itemId && listModelId[i] == modelId)
                    {
                        isExist = true;
                        index = i;
                        break;
                    }
                }
                if (isExist)
                {
                    listQuantity[index] = listQuantity[index] + 1;
                }
                else
                {
                    listItemId.Add(itemId);
                    listModelId.Add(modelId);
                    listThumbnail.Add(e.sku_image);
                    listQuantity.Add(1);

                    listItemName.Add(e.product_name);
                    listModelName.Add(e.sku_name);
                    float original_price = (float)Common.ConvertStringToFloat(e.original_price);
                    float seller_discount = (float)Common.ConvertStringToFloat(e.seller_discount);

                    list_model_discounted_price.Add(original_price - seller_discount);
                    list_model_original_price.Add(original_price);
                }
            }
        }

        public CommonOrder(Order order)
        {
            if(order.from != (EOrderFrom)EOrderFrom.VOI_BE_NHO)
            {
                ecommerceName = Common.eManual;
            }
            else
            {
                ecommerceName = Common.ePlayWithMe;
            }

            id = order.id;
            code = order.code;
            shipCode = string.Empty;
            status = OrderStatus.GetOrderStatus(order.OrderStatus);
            messageToSeller = order.note;
            isExpress = false;
            created_at = order.time.HasValue ? order.time.Value : new DateTime();
            update_time = order.time.HasValue ? order.time.Value : new DateTime();
            listItemId = new List<long>();
            listModelId = new List<long>();
            listThumbnail = new List<string>();
            listQuantity = new List<long>();
            listItemName = new List<string>();
            listModelName = new List<string>();
            listMapping = new List<List<Mapping>>();
            list_model_discounted_price = new List<float>();
            list_model_original_price = new List<float>();

            foreach (OrderDetail e in order.lsOrderDetail)
            {
                listItemId.Add(e.sanPhamId);
                listModelId.Add(-1);
                if(order.from != (EOrderFrom)EOrderFrom.VOI_BE_NHO) // Lấy src của sản phẩm thật trong kho
                {
                    listThumbnail.Add(Common.GetFirstProductImageSrc(e.sanPhamId.ToString()));
                }
                else
                {
                    // Lấy src của sản phẩm voi bé nhỏ
                    listThumbnail.Add(Common.GenerateV320RelativeSanPhamMediaUrl(
                        e.CoverImageFileName, e.sanPhamId));
                }
                listQuantity.Add(e.quantity);
                listItemName.Add(e.name);
                listModelName.Add("");
                list_model_discounted_price.Add((float)e.price);
                list_model_original_price.Add((float)e.bookCoverPrice);
            }
        }

        //public void GeneralMappingOfManualOrder()
        //{
        //    // Đơn hàng thủ công, mapping với chính nó luôn
        //    foreach (var item in listItemId)
        //    {
        //        listMapping.Add(new List<Models.Mapping> { new Models.Mapping { itemId = item } });
        //    }
        //}
    }
}
