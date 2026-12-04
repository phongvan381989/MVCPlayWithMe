using MVCPlayWithMe.Controllers.ProductSupporting;
using MVCPlayWithMe.General;
using MVCPlayWithMe.Models.Order;
using MVCPlayWithMe.OpenPlatform.API.CassoInvoiceAPI;
using MVCPlayWithMe.OpenPlatform.Model;
using MVCPlayWithMe.OpenPlatform.Model.CassoInvoiceApp;
using MySqlConnector;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
//using static Google.Protobuf.Collections.MapField<TKey, TValue>;
using static MVCPlayWithMe.General.Common;

namespace MVCPlayWithMe.Controllers
{
    public class EInvoiceController : BasicController
    {
        /// <summary>
        /// Trang quản lý hóa đơn điện tử
        /// </summary>
        public async Task<ActionResult> Index()
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return AuthenticationFail();
            }
            return View();
        }

        /// <summary>
        /// Lấy danh sách hóa đơn
        /// </summary>
        [HttpPost]
        public async Task<string> GetList(string fromDate = null)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            DateTime? fromDateTime = null;
            if (!string.IsNullOrEmpty(fromDate))
            {
                DateTime temp;
                if (DateTime.TryParse(fromDate, out temp))
                {
                    fromDateTime = temp;
                }
            }

            List<EInvoice> list = await EInvoiceMySql.GetAllAsync(fromDateTime);
            return JsonConvert.SerializeObject(list);
        }

        /// <summary>
        /// Thêm hóa đơn mới
        /// </summary>
        [HttpPost]
        public async Task<string> Insert(string code, int ecommerce, string orderStatus, float moneySum, int invoiceStatus, string note)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            EInvoice invoice = new EInvoice
            {
                Code = code,
                ECommmerce = ecommerce,
                OrderStatus = orderStatus,
                MoneySum = moneySum,
                InvoiceStatus = invoiceStatus,
                Note = note,
                InvoiceDate = DateTime.Now
            };

            MySqlResultState result = new MySqlResultState();
            using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            {
                try
                {
                    await conn.OpenAsync();
                    result = await EInvoiceMySql.InsertAsync(invoice, conn);
                }
                catch (Exception ex)
                {
                    // Handle exception
                    Common.SetResultException(ex, result);
                }
            }
            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Cập nhật trạng thái hóa đơn
        /// </summary>
        [HttpPost]
        public async Task<string> UpdateStatus(int id, int invoiceStatus, string invoiceCode, string note)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = await EInvoiceMySql.UpdateInvoiceStatusAsync(id, invoiceStatus, invoiceCode ?? string.Empty, note ?? string.Empty);
            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Xóa hóa đơn
        /// </summary>
        [HttpPost]
        public async Task<string> Delete(int id)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = await EInvoiceMySql.DeleteAsync(id);
            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Trang chi tiết đơn hàng
        /// </summary>
        public async Task<ActionResult> Order(string ecommerce, string orderCode)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return AuthenticationFail();
            }

            ViewBag.EType = ecommerce;
            ViewBag.OrderId = orderCode;
            return View();
        }

        /// <summary>
        /// Lấy danh sách đơn hàng cần xuất hóa đơn theo ngày (cho Export CSV)
        /// </summary>
        [HttpPost]
        public async Task<string> GetOrdersForExport(string date = null)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            if (string.IsNullOrEmpty(date))
            {
                return JsonConvert.SerializeObject(new List<object>());
            }

            DateTime selectedDate;
            if (!DateTime.TryParse(date, out selectedDate))
            {
                return JsonConvert.SerializeObject(new List<object>());
            }

            // Lấy danh sách einvoice cần xuất
            List<EInvoice> einvoices = await EInvoiceMySql.GetOrdersForExportAsync(selectedDate);

            // Lấy thông tin chi tiết đơn hàng
            List<CommonOrder> commonOrders = new List<CommonOrder>();
            using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            {
                await conn.OpenAsync();
                {
                    foreach (var einvoice in einvoices)
                    {
                        
                        var commonOrder = await CommonProductSupporting.GetOrderDetailIncludeDiscount(
                            Common.GetStringFromEECommerceType((Common.EECommerceType)einvoice.ECommmerce), einvoice.Code, conn);
                        if(commonOrder != null)
                        {
                            commonOrders.Add(commonOrder);
                        }    
                    }
                }
            }

            return JsonConvert.SerializeObject(commonOrders);
        }

        /// <summary>
        /// Tạo hóa đơn nháp từ đơn hàng
        /// </summary>
        [HttpPost]
        public async Task<string> CreateDraftInvoice()
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            try
            {
                // Đọc JSON body
                string body;
                using (var reader = new System.IO.StreamReader(Request.InputStream))
                {
                    body = await reader.ReadToEndAsync();
                }

                // Deserialize trực tiếp thành CommonOrder
                CommonOrder order = JsonConvert.DeserializeObject<CommonOrder>(body);

                if (order == null)
                {
                    result.State = EMySqlResultState.INVALID;
                    result.Message = "Không parse được dữ liệu đơn hàng";
                    return JsonConvert.SerializeObject(result);
                }
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    Boolean hasCasso = await EInvoiceMySql.HasCassoInvoiceLookUpInfoAsync(order.code,
                    Common.GetEECommerceTypeFromString(order.ecommerceName), conn);
                    if (hasCasso)
                    {
                        result.State = EMySqlResultState.EXIST;
                        result.Message = "Đã có hóa đơn nháp. Đơn đã có mã tìm kiếm, id hóa đơn trên hệ thống Casso. KHông được tạo mới";
                        return JsonConvert.SerializeObject(result);
                    }

                    if(!CommonCassoInvoiceAPI.CheckOrderCanIssueInvoice(order))
                    {
                        result.State = EMySqlResultState.ERROR;
                        result.Message = "Đơn hàng không thể tạo hóa đơn";
                        return JsonConvert.SerializeObject(result);
                    }

                    // Tạo request body
                    OpenApiCreateInvoiceBody request = new OpenApiCreateInvoiceBody(order);

                    // Gọi API Casso
                    CassoResponse<OpenApiInvoiceResource> response =
                        await CommonCassoInvoiceAPI.CreateDraftInvoiceAsync(request);

                    if (response.IsSucceed)
                    {
                        result = await EInvoiceMySql.UpdateCassoInvoiceLookUpInfoAsync(order.code,
                            Common.GetEECommerceTypeFromString(order.ecommerceName),
                            response.data.id, response.data.lookupCode, 0, conn);
                        result.myJson = new
                        {
                            success = true,
                            message = "Tạo hóa đơn nháp thành công",
                            invoiceId = response.data.id,
                            lookupCode = response.data.lookupCode,
                            invoiceNumber = response.data.invoiceNumber,
                            status = response.data.status
                        };
                        return JsonConvert.SerializeObject(result);
                    }
                    else
                    {
                        result.State = EMySqlResultState.ERROR;
                        result.Message = $"Lỗi từ Casso: {response.message}";
                        return JsonConvert.SerializeObject(result);
                    }
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
                return JsonConvert.SerializeObject(result);
            }
        }

        /// <summary>
        /// Xuất hóa đơn (phát hành lên cơ quan thuế)
        /// </summary>
        [HttpPost]
        public async Task<string> IssueInvoice()
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            try
            {
                // Đọc JSON body
                string body;
                using (var reader = new System.IO.StreamReader(Request.InputStream))
                {
                    body = await reader.ReadToEndAsync();
                }

                // Deserialize trực tiếp thành CommonOrder
                CommonOrder order = JsonConvert.DeserializeObject<CommonOrder>(body);

                if (order == null)
                {
                    result.State = EMySqlResultState.INVALID;
                    result.Message = "Không parse được dữ liệu đơn hàng";
                    return JsonConvert.SerializeObject(result);
                }
                EECommerceType ecommerce = Common.GetEECommerceTypeFromString(order.ecommerceName);
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    Boolean hasCasso = await EInvoiceMySql.HasCassoInvoiceLookUpInfoAsync(order.code,
                    ecommerce, conn);
                    if (hasCasso)
                    {
                        result.State = EMySqlResultState.EXIST;
                        result.Message = "Đã có hóa đơn nháp. Đơn đã có mã tìm kiếm, id hóa đơn trên hệ thống Casso. KHông được tạo mới";
                        return JsonConvert.SerializeObject(result);
                    }

                    if(!CommonCassoInvoiceAPI.CheckOrderCanIssueInvoice(order))
                    {
                        result.State = EMySqlResultState.INVALID;
                        result.Message = "Đơn hàng có sản phẩm không hợp lệ. Không thể tạo hóa đơn.";
                        return JsonConvert.SerializeObject(result);
                    }

                    if (!CommonCassoInvoiceAPI.CheckOrderCanIssueInvoice(order))
                    {
                        result.State = EMySqlResultState.ERROR;
                        result.Message = "Đơn hàng không thể tạo hóa đơn";
                        return JsonConvert.SerializeObject(result);
                    }

                    // Tạo request body
                    OpenApiCreateInvoiceBody request = new OpenApiCreateInvoiceBody(order);

                    // Gọi API Casso để xuất hóa đơn
                    CassoResponse<OpenApiInvoiceResource> response =
                        await CommonCassoInvoiceAPI.IssueInvoiceAsync(request);

                    if (response.IsSucceed)
                    {
                        // Check tồn tại
                        //Lấy EInvoice từ DB
                        EInvoice invoice = await EInvoiceMySql.GetByCodeAndECommerceAsync(order.code,
                            ecommerce,
                            conn);
                        if (invoice == null)
                        {
                            // Insert invoice mới vào DB
                            EInvoice newInvoice = new EInvoice
                            {
                                Code = order.code,
                                ECommmerce = (int)ecommerce,
                                OrderStatus = order.status,
                                MoneySum = 0,
                                InvoiceStatus = 1,
                                Note = null,
                                InvoiceDate = DateTime.Now,
                                NeedInvoice = 1,
                                NeedInvoiceUpdateTime = DateTime.Now,
                                InvoiceLookupCode = response.data.lookupCode,
                                InvoiceId = response.data.id,
                                InvoiceNumber = 0
                            };

                            result = await EInvoiceMySql.InsertAsync(newInvoice, conn);
                        }
                        else
                        {
                            // Cập nhật InvoiceId và LookupCode vào DB
                            result = await EInvoiceMySql.UpdateCassoInvoiceLookUpInfoAsync(
                                order.code,
                                ecommerce,
                                response.data.id,
                                response.data.lookupCode, 1, conn);
                        }
                        if (result.State == EMySqlResultState.OK)
                        {
                            result.myJson = new
                            {
                                success = true,
                                message = "Xuất hóa đơn thành công!",
                                invoiceId = response.data.id,
                                lookupCode = response.data.lookupCode,
                                invoiceNumber = response.data.invoiceNumber,
                                status = response.data.status,
                                taxAuthorityCode = response.data.taxAuthorityCode
                            };
                        }
                        return JsonConvert.SerializeObject(result);
                    }
                    else
                    {
                        result.State = EMySqlResultState.ERROR;
                        result.Message = $"Lỗi từ Casso: {response.message}";
                        return JsonConvert.SerializeObject(result);
                    }
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
                return JsonConvert.SerializeObject(result);
            }
        }

        /// <summary>
        /// Trang kiểm tra hóa đơn cần sửa đổi
        /// </summary>
        public async Task<ActionResult> Check()
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return AuthenticationFail();
            }
            return View();
        }

        /// <summary>
        /// Lấy danh sách đơn cần kiểm tra hóa đơn
        /// </summary>
        [HttpPost]
        public async Task<string> GetCheckInvoiceList(int? isDone = null)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            List<ECommerceOrderCheckInvoice> list;

            if (isDone.HasValue)
            {
                list = await ECommerceOrderCheckInvoiceMySql.GetByIsDoneAsync(isDone.Value);
            }
            else
            {
                list = await ECommerceOrderCheckInvoiceMySql.GetAllAsync();
            }

            return JsonConvert.SerializeObject(list);
        }

        /// <summary>
        /// Cập nhật trạng thái đã kiểm tra xong (IsDone = 1)
        /// </summary>
        [HttpPost]
        public async Task<string> UpdateCheckInvoiceStatus(int id)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = await ECommerceOrderCheckInvoiceMySql.UpdateIsDoneByIdAsync(id);
            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Lấy ký tự bỏ qua từ tb_casso_authen và cập nhật vào OpenApiCreateInvoiceBody
        /// </summary>
        [HttpPost]
        public async Task<string> LoadSkippingCharacters()
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            try
            {
                // Lấy thông tin từ database
                CassoAuthen authen = await CassoAuthenMySql.GetAsync();

                if (authen == null)
                {
                    return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.EXCEPTION, "Không tìm thấy thông tin Casso Authen"));
                }

                // Cập nhật vào biến static
                string characters = authen.SkippingCharacters ?? string.Empty;
                OpenApiCreateInvoiceBody.SetSkippingCharacters(characters);

                // Lấy lại để confirm
                string currentCharacters = OpenApiCreateInvoiceBody.GetSkippingCharacters();

                return JsonConvert.SerializeObject(new
                {
                    State = 0,
                    Message = $"Đã tải ký tự bỏ qua: '{currentCharacters}'",
                    Characters = currentCharacters
                });
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn($"LoadSkippingCharacters error: {ex.Message}");
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.EXCEPTION, $"Lỗi: {ex.Message}"));
            }
        }

        /// <summary>
        /// Lấy chi tiết hóa đơn từ Casso theo sàn và mã đơn
        /// Bước 1: Lấy InvoiceId từ tb_einvoice
        /// Bước 2: Gọi Casso API lấy invoiceNumber
        /// Bước 3: Cập nhật invoiceNumber vào tb_einvoice
        /// Bước 4: Trả về EInvoice đã cập nhật
        /// </summary>
        [HttpPost]
        public async Task<string> GetInvoiceDetailFromCasso(int? ecommerce = null, string orderCode = null)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();

            try
            {
                // Đọc từ JSON body nếu không có parameters
                if (ecommerce == null || string.IsNullOrEmpty(orderCode))
                {
                    using (var reader = new System.IO.StreamReader(Request.InputStream))
                    {
                        string body = await reader.ReadToEndAsync();
                        var jsonData = JsonConvert.DeserializeObject<Dictionary<string, object>>(body);

                        if (jsonData != null)
                        {
                            if (jsonData.ContainsKey("ecommerce"))
                                ecommerce = Convert.ToInt32(jsonData["ecommerce"]);
                            if (jsonData.ContainsKey("orderCode"))
                                orderCode = jsonData["orderCode"]?.ToString();
                        }
                    }
                }

                // Validate input
                if (ecommerce == null || string.IsNullOrEmpty(orderCode))
                {
                    result.State = EMySqlResultState.INVALID;
                    result.Message = "Thiếu thông tin sàn hoặc mã đơn hàng.";
                    return JsonConvert.SerializeObject(result);
                }

                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();

                    // Bước 1: Lấy EInvoice từ DB
                    EInvoice invoice = await EInvoiceMySql.GetByCodeAndECommerceAsync(orderCode, (EECommerceType)ecommerce.Value, conn);

                    if (invoice == null)
                    {
                        result.State = EMySqlResultState.INVALID;
                        result.Message = $"Không tìm thấy hóa đơn với mã đơn: {orderCode}, sàn: {ecommerce}";
                        return JsonConvert.SerializeObject(result);
                    }

                    if (string.IsNullOrEmpty(invoice.InvoiceId))
                    {
                        result.Message = "Đơn hàng chưa có InvoiceId (chưa xuất hóa đơn).";
                        result.myJson = invoice;
                        return JsonConvert.SerializeObject(result);
                    }

                    // Đã có số hóa đơn ở db
                    if (invoice.InvoiceNumber > 0)
                    {
                        result.myJson = invoice;
                        return JsonConvert.SerializeObject(result);
                    }
                    // Bước 2: Gọi Casso API lấy chi tiết hóa đơn
                    var cassoResponse = await CommonCassoInvoiceAPI.GetInvoiceByIdAsync(invoice.InvoiceId);

                    if (cassoResponse == null || cassoResponse.code != "SUCCEED")
                    {
                        result.State = EMySqlResultState.ERROR;
                        result.Message = $"Lỗi khi gọi Casso API: {cassoResponse?.message ?? "Không có response"}";
                        return JsonConvert.SerializeObject(result);
                    }

                    if (cassoResponse.data == null)
                    {
                        result.State = EMySqlResultState.ERROR;
                        result.Message = "Casso API không trả về dữ liệu hóa đơn.";
                        return JsonConvert.SerializeObject(result);
                    }

                    string invoiceNumber = cassoResponse.data.invoiceNumber;

                    if (string.IsNullOrEmpty(invoiceNumber))
                    {
                        result.State = EMySqlResultState.INVALID;
                        result.Message = "Hóa đơn chưa có số (invoiceNumber null). Có thể hóa đơn chưa được phát hành.";
                        return JsonConvert.SerializeObject(result);
                    }

                    // Parse invoiceNumber sang int
                    int invoiceNumberInt;
                    if (!int.TryParse(invoiceNumber, out invoiceNumberInt))
                    {
                        result.State = EMySqlResultState.INVALID;
                        result.Message = $"Số hóa đơn không hợp lệ: '{invoiceNumber}' (không phải số nguyên).";
                        return JsonConvert.SerializeObject(result);
                    }

                    // Bước 3: Cập nhật InvoiceNumber vào DB
                    MySqlResultState updateResult = await EInvoiceMySql.UpdateInvoiceNumberAsync(
                        orderCode,
                        (EECommerceType)ecommerce.Value,
                        invoiceNumberInt,
                        conn);

                    if (updateResult.State != EMySqlResultState.OK)
                    {
                        result.State = updateResult.State;
                        result.Message = updateResult.Message;
                        return JsonConvert.SerializeObject(result);
                    }

                    // Bước 4: Cập nhật object và trả về
                    invoice.InvoiceNumber = invoiceNumberInt;

                    result.Message = $"Lấy thành công số hóa đơn: {invoiceNumber}";
                    result.myJson = invoice;
                }

                return JsonConvert.SerializeObject(result);
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn($"GetInvoiceDetailFromCasso error: {ex.ToString()}");
                Common.SetResultException(ex, result);
                return JsonConvert.SerializeObject(result);
            }
        }
    }
}
