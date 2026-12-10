using MVCPlayWithMe.General;
using MVCPlayWithMe.General.ClaudeAI;
using MVCPlayWithMe.Models;
using MVCPlayWithMe.Models.SanPhamModel;
using MVCPlayWithMe.Models.ProductModel;
using MVCPlayWithMe.OpenPlatform.Model;
using MySqlConnector;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace MVCPlayWithMe.Controllers
{
    public class SanPhamController : BasicController
    {
        public SanPhamController() : base()
        {
        }

        /// <summary>
        /// Trang tạo mới sản phẩm
        /// </summary>
        public async Task<ActionResult> Create()
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return AuthenticationFail();
            }

            return View();
        }

        /// <summary>
        /// Trang tìm kiếm và liệt kê sản phẩm
        /// </summary>
        public async Task<ActionResult> Search()
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return AuthenticationFail();
            }

            return View();
        }

        /// <summary>
        /// Trang cập nhật/xóa sản phẩm
        /// </summary>
        public async Task<ActionResult> UpdateDelete(int id)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return AuthenticationFail();
            }

            ViewBag.SanPhamId = id;
            return View();
        }

        /// <summary>
        /// Lấy sản phẩm theo ID
        /// </summary>
        [HttpPost]
        public async Task<string> GetSanPhamFromId(int id)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(null);
            }

            SanPham sanPham = await SanPhamMySql.GetByIdAsync(id);
            return JsonConvert.SerializeObject(sanPham);
        }

        /// <summary>
        /// Lấy danh sách tất cả sản phẩm
        /// </summary>
        [HttpPost]
        public async Task<string> GetAllSanPham()
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new List<SanPham>());
            }

            List<SanPham> list = await SanPhamMySql.GetAllAsync();
            return JsonConvert.SerializeObject(list);
        }

        // Lấy danh sách sản phẩm bán web của combo
        [HttpPost]
        public async Task<JsonResult> GetListSanPhamOfCombo(int id)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return Json(new List<SanPham>(), JsonRequestBehavior.AllowGet);
            }

            List<SanPham> list = await SanPhamMySql.GetListSanPhamOfComboAsync(id);
            foreach(var sp in list)
            {
                sp.Mappings = await SanPhamMappingMySql.GetListBySanPhamBanIdAsync(sp.Id);
                sp.MediaList = await SanPhamMediaMySql.GetListBySanPhamIdAsync(sp.Id);
            }    
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Lấy danh sách tất cả sản phẩm với thông tin cơ bản (Basic Info) để tối ưu performance
        /// </summary>
        /// <returns>Danh sách sản phẩm</returns>
        public async Task<string> GetAllForSearchAsync()
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new List<AdminSanPhamSearchInfo>());
            }
                List<AdminSanPhamSearchInfo> list = await SanPhamMySql.GetAllForSearchAsync();
                return JsonConvert.SerializeObject(list);
            }
        /// <summary>
        /// Thêm mới sản phẩm
        /// </summary>
        [HttpPost]
        public async Task<string> AddNewSanPham()
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            // Đọc JSON từ request body
            Request.InputStream.Position = 0;
            string json = new StreamReader(Request.InputStream).ReadToEnd();
            SanPham sanPham = JsonConvert.DeserializeObject<SanPham>(json);

            MySqlResultState result = await SanPhamMySql.InsertAsync(sanPham);

            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Cập nhật 1 field riêng lẻ của sản phẩm
        /// </summary>
        [HttpPost]
        public async Task<string> UpdateSanPhamField(int sanPhamId, string fieldName, string fieldValue)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();

            try
            {
                //// Whitelist: allowed columns
                //var allowedColumns = new HashSet<string>
                //{
                //    "Code", "Barcode", "Name", "ShortName", "ComboId", "CategoryId", "BookCoverPrice",
                //    "Author", "Translator", "PublisherId", "PublishingCompany", "PublishingTime",
                //    "ProductLong", "ProductWide", "ProductHigh", "ProductWeight", "PositionInWarehouse",
                //    "HardCover", "MinAge", "MaxAge", "ParentId", "Republish", "Detail", "Status",
                //    "Quantity", "PageNumber", "Discount", "Language", "Date", "SoldQuantity", "URL", "SEOKeyword"
                //};

                //// Validate column name
                //if (!allowedColumns.Contains(fieldName))
                //{
                //    result.State = EMySqlResultState.ERROR;
                //    result.Message = $"Field '{fieldName}' không hợp lệ.";
                //    return JsonConvert.SerializeObject(result);
                //}

                //// Parse value theo kiểu dữ liệu
                //object paramValue;

                //// String nullable fields
                //if (new[] { "Code", "Barcode", "ShortName", "Author", "Translator", "PublishingCompany",
                //            "PositionInWarehouse", "Detail", "Language", "URL", "SEOKeyword" }.Contains(fieldName))
                //{
                //    paramValue = string.IsNullOrWhiteSpace(fieldValue) ? (object)DBNull.Value : fieldValue;
                //}
                //// String NOT NULL fields
                //else if (fieldName == "Name")
                //{
                //    paramValue = fieldValue;
                //}
                //// Int NOT NULL fields (default 0)
                //else if (new[] { "BookCoverPrice", "ProductLong", "ProductWide", "ProductHigh", "ProductWeight",
                //                 "Status", "Quantity" }.Contains(fieldName))
                //{
                //    paramValue = int.TryParse(fieldValue, out int intVal) ? intVal : 0;
                //}
                //// Int nullable fields (-1 = NULL)
                //else if (new[] { "ComboId", "CategoryId", "PublisherId", "PublishingTime", "HardCover",
                //                 "MinAge", "MaxAge", "ParentId", "Republish", "PageNumber", "SoldQuantity" }.Contains(fieldName))
                //{
                //    paramValue = int.TryParse(fieldValue, out int intVal) && intVal != -1 ? (object)intVal : DBNull.Value;
                //}
                //// Float field
                //else if (fieldName == "Discount")
                //{
                //    paramValue = float.TryParse(fieldValue, out float floatVal) ? floatVal : 0;
                //}
                //// DateTime field
                //else if (fieldName == "Date")
                //{
                //    paramValue = DateTime.TryParse(fieldValue, out DateTime dateVal) ? (object)dateVal : DBNull.Value;
                //}
                //else
                //{
                //    paramValue = fieldValue;
                //}

                // UPDATE chỉ 1 field
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    string sql = $"UPDATE tb_san_pham SET {fieldName} = @value WHERE id = @sanPhamId";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@value", fieldValue);
                        cmd.Parameters.AddWithValue("@sanPhamId", sanPhamId);

                        int rowsAffected = await cmd.ExecuteNonQueryAsync();

                        if (rowsAffected > 0)
                        {
                            result.State = EMySqlResultState.OK;
                            result.Message = $"Cập nhật {fieldName} thành công.";
                        }
                        else
                        {
                            result.State = EMySqlResultState.ERROR;
                            result.Message = "Không tìm thấy sản phẩm để cập nhật.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }

            return JsonConvert.SerializeObject(result);
        }

        public async Task<MySqlResultState> SetNameFromComboCategoryCore(int sanPhamId, string comboName = null, string categoryName = null)
        {
            MySqlResultState result = new MySqlResultState();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();

                    // Lấy tên hiện tại của sản phẩm
                    string currentName = "";

                    using (MySqlCommand cmdGet = new MySqlCommand(
                        "SELECT Name FROM tb_san_pham WHERE Id = @sanPhamId", conn))
                    {
                        cmdGet.Parameters.AddWithValue("@sanPhamId", sanPhamId);
                        using (var reader = await cmdGet.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                currentName = reader.GetString(0);
                            }
                            else
                            {
                                result.State = EMySqlResultState.ERROR;
                                result.Message = "Không tìm thấy sản phẩm.";
                                return result;
                            }
                        }
                    }

                    // Sinh tên mới bằng GenerateNameCore
                    string newName = Product.GenerateNameCore(currentName, comboName ?? "", categoryName ?? "");

                    // UPDATE: ShortName = tên cũ, Name = tên mới
                    string sql = @"
                        UPDATE tb_san_pham
                        SET ShortName = Name,
                            Name = @newName
                        WHERE Id = @sanPhamId";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@newName", newName);
                        cmd.Parameters.AddWithValue("@sanPhamId", sanPhamId);

                        int rowsAffected = await cmd.ExecuteNonQueryAsync();

                        if (rowsAffected > 0)
                        {
                            result.State = EMySqlResultState.OK;
                            result.Message = newName;
                        }
                        else
                        {
                            result.State = EMySqlResultState.ERROR;
                            result.Message = "Không thể cập nhật sản phẩm.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }
            return result;
        }

        /// <summary>
        /// Sinh tên tự động bằng GenerateNameCore
        /// - Lấy tên hiện tại (ShortName hoặc Name)
        /// - Gọi GenerateNameCore(name, comboName, categoryName)
        /// - UPDATE: ShortName = Name cũ, Name = tên mới từ GenerateNameCore
        /// </summary>
        [HttpPost]
        public async Task<string> SetNameFromComboCategory(int sanPhamId, string comboName = null, string categoryName = null)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            return JsonConvert.SerializeObject(await SetNameFromComboCategoryCore(sanPhamId, comboName, categoryName));
        }

        /// <summary>
        /// Tạo sản phẩm combo mới từ các sản phẩm trong combo
        /// - Tạo sản phẩm bán (tb_san_pham) mới
        /// - Sinh mapping tới các sản phẩm kho (tbProducts) trong combo
        /// - Tính giá tổng
        /// - Chép ảnh đại diện
        /// - Chép thuộc tính từ 1 sản phẩm bất kỳ
        /// </summary>
        [HttpPost]
        public async Task<string> CreateNewComboProduct(int comboId, string comboName, string categoryName)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();

                    // 2. Lấy danh sách sản phẩm trong combo (từ tbProducts)
                    Combo combo = await ComboMySql.GetComboAsync(comboId);

                    // 3. Lấy sản phẩm đầu tiên để chép thuộc tính
                    Product firstPro = combo.products[0];

                    // 5. Tạo sản phẩm mới
                    string newName = Product.GenerateNameCore(string.Empty, comboName, categoryName);
                    if(newName.StartsWith("sách", StringComparison.OrdinalIgnoreCase))
                    {
                        newName = $"Bộ {newName} - {combo.products.Count} Cuốn";
                    }

                    SanPham newSanPham = new SanPham
                    {
                        Name = newName,
                        ShortName = "Combo " + combo.products.Count + " Cuốn",
                        ComboId = comboId,
                        CategoryId = firstPro.categoryId,
                        PublisherId = firstPro.publisherId,
                        PublishingCompany = firstPro.publishingCompany,
                        Author = firstPro.author,
                        Translator = firstPro.translator,
                        BookCoverPrice = 0,
                        SalePrice = 0,
                        Discount = 0, // Tính sau nếu cần
                        Quantity = 0, // Set sau khi tính tồn kho
                        HardCover = (ESanPhamCoverType)firstPro.hardCover,
                        Language = firstPro.language,
                        ProductLong = firstPro.productLong,
                        ProductWide = firstPro.productWide,
                        ProductHigh = firstPro.productHigh,
                        ProductWeight = firstPro.productWeight,
                        PageNumber = 0, // Tổng số trang
                        PublishingTime = firstPro.publishingTime,
                        MinAge = firstPro.minAge,
                        MaxAge = firstPro.maxAge,
                        Status = ESanPhamStatus.DANG_KINH_DOANH,
                        Code = "", // Để trống
                        Barcode = "", // Để trống
                        Detail = combo.detail
                    };

                    // 6. Insert sản phẩm
                    MySqlResultState insertResult = await SanPhamMySql.InsertAsync(newSanPham);
                    if (insertResult.State != EMySqlResultState.OK)
                    {
                        result.State = EMySqlResultState.ERROR;
                        result.Message = "Lỗi khi tạo sản phẩm: " + insertResult.Message;
                        return JsonConvert.SerializeObject(result);
                    }

                    int newSanPhamId = newSanPham.Id;

                    // 7. Tạo mapping cho từng sản phẩm trong combo
                    foreach (var pro in combo.products)
                    {
                        string sqlMapping = @"
                            INSERT INTO tb_san_pham_mapping (SanPhamBanId, SanPhamKhoId, Quantity)
                            VALUES (@sanPhamId, @SanPhamKhoId, 1)";

                        using (MySqlCommand cmdMapping = new MySqlCommand(sqlMapping, conn))
                        {
                            cmdMapping.Parameters.AddWithValue("@sanPhamId", newSanPhamId);
                            cmdMapping.Parameters.AddWithValue("@SanPhamKhoId", pro.id);
                            await cmdMapping.ExecuteNonQueryAsync();
                        }
                    }

                    // Tính toán tiền
                    result = await CalculateAndUpdateSalePriceCore(newSanPhamId);
                    if (insertResult.State != EMySqlResultState.OK)
                    {
                        return JsonConvert.SerializeObject(result);
                    }

                    // 8. Chép ảnh đại diện từ sản phẩm đầu tiên
                    result = await CopyCoversFromComboProductsCore(newSanPhamId, comboId);
                    if (insertResult.State != EMySqlResultState.OK)
                    {
                        return JsonConvert.SerializeObject(result);
                    }

                    result.myAnything = newSanPhamId;
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }

            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Cập nhật sản phẩm
        /// </summary>
        [HttpPost]
        public async Task<string> UpdateSanPham()
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            // Đọc JSON từ request body
            Request.InputStream.Position = 0;
            string json = new StreamReader(Request.InputStream).ReadToEnd();
            SanPham sanPham = JsonConvert.DeserializeObject<SanPham>(json);

            MySqlResultState result = await SanPhamMySql.UpdateAsync(sanPham);

            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Xóa sản phẩm
        /// </summary>
        [HttpPost]
        public async Task<string> DeleteSanPham(int id)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();

            try
            {
                // Xóa media folder nếu có
                string path = Common.GetAbsoluteSanPhamMediaFolderPath(id.ToString());
                if (path != null)
                {
                    Common.DeleteMediaFolder(path);
                }

                // Xóa tất cả media metadata trong tb_san_pham_media
                MySqlResultState mediaResult = await SanPhamMediaMySql.DeleteBySanPhamIdAsync(id);
                if (mediaResult.State == EMySqlResultState.OK)
                {
                    MyLogger.GetInstance().Info($"Deleted all media metadata for SanPhamId: {id}");
                }

                // Xóa tất cả mapping trong tb_san_pham_mapping
                MySqlResultState mappingResult = await SanPhamMappingMySql.DeleteBySanPhamBanIdAsync(id);
                if (mappingResult.State == EMySqlResultState.OK)
                {
                    MyLogger.GetInstance().Info($"Deleted all kho mappings for SanPhamId: {id}");
                }

                // Xóa sản phẩm trong tb_san_pham
                result = await SanPhamMySql.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }

            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Upload media (ảnh/video) cho sản phẩm
        /// Header cần có: fileName (tên file gốc), productId, sanPhamName (tên sản phẩm)
        /// Tên file sẽ là: {slug-san-pham}-{slug-ten-file-goc}.webp
        /// VD: Harry Potter + "Ảnh Bìa.jpg" -> "harry-potter-anh-bia.webp"
        /// Nếu trùng tên (không kể extension) -> XÓA file cũ, lưu file mới
        /// </summary>
        [HttpPost]
        public async Task<string> UploadMedia(string sanPhamId)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            if (string.IsNullOrWhiteSpace(sanPhamId))
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.INVALID, "ID sản phẩm không hợp lệ"));
            }

            string path = Common.GetAbsoluteSanPhamMediaFolderPath(sanPhamId);
            if (path == null)
            {
                path = Common.CreateAbsoluteSanPhamMediaFolderPath(sanPhamId);
            }

            MySqlResultState result = new MySqlResultState();

            try
            {
                var length = Request.ContentLength;
                var bytes = new byte[length];
                Request.InputStream.Read(bytes, 0, length);

                // Decode headers (vì client encode để hỗ trợ tiếng Việt)
                var originalFileName = HttpUtility.UrlDecode(Request.Headers["fileName"]);
                var sanPhamName = HttpUtility.UrlDecode(Request.Headers["sanPhamName"]);
                string ext = Path.GetExtension(originalFileName).ToLower();


                if (length > 0)
                {
                    // Tạo tên file mới: {slug-san-pham}-{slug-ten-file-goc}.ext
                    string newFileName = Common.GenerateImageFileName(sanPhamName, originalFileName);
                    if (!Common.ImageExtensions.Contains(ext))
                    {
                        newFileName = Common.GenerateVideoFileName(sanPhamName, originalFileName);
                    }

                    //NOTE: Không cần xóa vì tên mới có chuỗi ngẫu nhiên sẽ không trùng
                    //// XÓA tất cả file cùng tên (không kể extension) nếu có
                    //// VD: Xóa harry-potter-anh-bia.jpg, harry-potter-anh-bia.webp
                    //Common.DeleteImageVideoWithoutExtension(Path.Combine(path, newFileName));

                    // Lưu file mới
                    string saveToFileLoc = Path.Combine(path, newFileName);
                    using (var fileStream = new FileStream(saveToFileLoc, FileMode.Create, FileAccess.ReadWrite))
                    {
                        fileStream.Write(bytes, 0, length);
                    }

                    // Convert ảnh sang WebP (sẽ xóa file gốc JPG/PNG)
                    string finalFileName = newFileName;
                    string mediaType = "video";
                    string videoPosterName = "";
                    uint mediaWidth = 0;
                    uint mediaHeight = 0;

                    if (Common.ImageExtensions.Contains(ext))
                    {
                        // Image: Convert sang WebP + lấy kích thước
                        var (width, height, fileName) = Common.ConvertSanPhamImageToWebP_Thumbnail(saveToFileLoc);
                        if (width == 0 || height == 0)
                        {
                            result.State = EMySqlResultState.ERROR;
                            result.Message = $"Failed to convert image to WebP: {saveToFileLoc}";
                            return JsonConvert.SerializeObject(result);
                        }

                        finalFileName = fileName;
                        mediaWidth = width;
                        mediaHeight = height;
                        mediaType = "image";
                    }
                    else
                    {
                        // Video: extract poster thumbnail + lấy kích thước video
                        videoPosterName = Path.GetFileNameWithoutExtension(finalFileName) + "-video-poster.webp";
                        var (width, height) = Common.ExtractVideoPoster(saveToFileLoc, videoPosterName);
                        if (width == 0 || height == 0)
                        {
                            result.State = EMySqlResultState.ERROR;
                            result.Message = $"Failed to extract video poster: {saveToFileLoc}";
                            return JsonConvert.SerializeObject(result);
                        }

                        mediaWidth = width;
                        mediaHeight = height;
                    }

                    // Insert metadata vào tb_san_pham_media
                    if (int.TryParse(sanPhamId, out int sanPhamIdInt))
                    {
                        result = await SanPhamMediaMySql.InsertAsync(new SanPhamMedia
                        {
                            SanPhamId = sanPhamIdInt,
                            MediaType = mediaType,
                            FileName = finalFileName,
                            Title = "",
                            AltText = "",
                            Description = "",
                            PosterImage = videoPosterName,
                            Width = mediaWidth,
                            Height = mediaHeight,
                            DisplayOrder = 38 //  hardcode 38 để ưu tiên hiển thị sau các ảnh khác (1-37) trong gallery,
                                              //  từ 38 trở đi dùng hiện thị cho phần mô tả sản phẩm
                        });

                        if (result.State != EMySqlResultState.OK)
                        {
                            MyLogger.GetInstance().Warn($"Failed to insert media metadata: {result.Message}");
                            return JsonConvert.SerializeObject(result);
                        }
                    }

                    result.Message = "Upload thành công: " + finalFileName;
                    MyLogger.GetInstance().Info($"Uploaded: {originalFileName} -> {finalFileName}");
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
                MyLogger.GetInstance().Warn($"Upload failed: {ex.Message}");
            }

            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Thêm ảnh cho sản phẩm từ file có sẵn trên server (không xử lý video).
        /// Convert sang WebP + sinh bản 320, sau đó lưu kích thước vào tb_san_pham_media.
        /// File nguồn được giữ nguyên.
        /// Để private: nếu public thì MVC coi là action, client gọi được với đường dẫn tùy ý.
        /// </summary>
        /// <param name="sanPhamId">Id sản phẩm bán</param>
        /// <param name="sanPhamName">Tên sản phẩm, dùng để đặt tên file</param>
        /// <param name="sourceFilePath">Đường dẫn tuyệt đối của file nguồn trên server</param>
        /// <param name="displayOrder">Thứ tự hiển thị</param>
        private async Task<MySqlResultState> AddImageFromServerFileCore(int sanPhamId, string sanPhamName,
            string sourceFilePath, int displayOrder = 38)
        {
            MySqlResultState result = new MySqlResultState();

            try
            {
                if (!System.IO.File.Exists(sourceFilePath))
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = $"Không tìm thấy file: {sourceFilePath}";
                    return result;
                }

                if (!Common.ImageExtensions.Contains(Path.GetExtension(sourceFilePath).ToLower()))
                {
                    result.State = EMySqlResultState.INVALID;
                    result.Message = $"File không phải ảnh: {sourceFilePath}";
                    return result;
                }

                string path = Common.GetAbsoluteSanPhamMediaFolderPath(sanPhamId.ToString());
                if (path == null)
                {
                    path = Common.CreateAbsoluteSanPhamMediaFolderPath(sanPhamId.ToString());
                }

                // Copy vào thư mục media vì hàm convert sẽ xóa file đầu vào
                string newFileName = Common.GenerateImageFileName(sanPhamName, Path.GetFileName(sourceFilePath));
                string saveToFileLoc = Path.Combine(path, newFileName);
                System.IO.File.Copy(sourceFilePath, saveToFileLoc, overwrite: true);

                var (width, height, fileName) = Common.ConvertSanPhamImageToWebP_Thumbnail(saveToFileLoc);
                if (width == 0 || height == 0)
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = $"Failed to convert image to WebP: {saveToFileLoc}";
                    return result;
                }

                result = await SanPhamMediaMySql.InsertAsync(new SanPhamMedia
                {
                    SanPhamId = sanPhamId,
                    MediaType = "image",
                    FileName = fileName,
                    Title = "",
                    AltText = "",
                    Description = "",
                    PosterImage = "",
                    Width = width,
                    Height = height,
                    DisplayOrder = displayOrder
                });
                if (result.State != EMySqlResultState.OK)
                {
                    MyLogger.GetInstance().Warn($"Failed to insert media metadata: {result.Message}");
                    return result;
                }

                result.Message = "Thêm ảnh thành công: " + fileName;
                MyLogger.GetInstance().Info($"Added image: {sourceFilePath} -> {fileName}");
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }

            return result;
        }

        public async Task<MySqlResultState> RenameMediaCore(int sanPhamId,
            string oldFileName, string newFileNameWithoutExt)
        {

            MySqlResultState result = new MySqlResultState();

            try
            {
                string path = Common.GetAbsoluteSanPhamMediaFolderPath(sanPhamId.ToString());
                if (path == null)
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Không tìm thấy thư mục media.";
                    return result;
                }

                // Validate tên mới
                if (string.IsNullOrWhiteSpace(newFileNameWithoutExt))
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Tên file mới không được để trống.";
                    return result;
                }

                // Lấy extension từ file cũ
                string extension = Path.GetExtension(oldFileName);
                //string oldFileNameWithoutExt = Path.GetFileNameWithoutExtension(oldFileName);

                //// Tạo slug cho tên mới
                //string newFileSlug = Common.ConvertToSlug(newFileName, 120);
                //if (string.IsNullOrWhiteSpace(newFileSlug))
                //    newFileSlug = "renamed";

                string newFileName = newFileNameWithoutExt + extension;

                // Kiểm tra tên mới có trùng với file khác không
                string newFullPath = Path.Combine(path, newFileName);
                if (System.IO.File.Exists(newFullPath) && !oldFileName.Equals(newFileName, StringComparison.OrdinalIgnoreCase))
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = $"Tên file '{newFileName}' đã tồn tại. Vui lòng chọn tên khác.";
                    return result;
                }

                // Rename file gốc
                string oldFullPath = Path.Combine(path, oldFileName);
                if (System.IO.File.Exists(oldFullPath))
                {
                    System.IO.File.Move(oldFullPath, newFullPath);
                }

                //// Rename WebP full size
                //string oldWebpPath = Path.ChangeExtension(oldFullPath, ".webp");
                //string newWebpPath = Path.Combine(path, Path.ChangeExtension(newFileNameWithExt, ".webp"));
                //if (System.IO.File.Exists(oldWebpPath))
                //{
                //    System.IO.File.Move(oldWebpPath, newWebpPath);
                //}

                // Rename WebP thumbnail trong _320
                //string parentDir = Directory.GetParent(path).FullName;
                //string folderName = new DirectoryInfo(path).Name;
                //string thumbFolder = Path.Combine(parentDir, folderName + "_320");
                string thumbFolder = Path.GetDirectoryName(path) + Common.tail320;

                string oldThumbPath = Path.Combine(thumbFolder, oldFileName);
                string newThumbPath = Path.Combine(thumbFolder, newFileName);
                if (!Common.ImageExtensions.Contains(extension))
                {
                    oldThumbPath = Path.Combine(thumbFolder, Path.GetFileNameWithoutExtension(oldFileName) + "-video-poster.webp");
                    newThumbPath = Path.Combine(thumbFolder, newFileNameWithoutExt + "-video-poster.webp");
                }

                if (System.IO.File.Exists(oldThumbPath))
                {
                    System.IO.File.Move(oldThumbPath, newThumbPath);
                }

                // Update FileName trong database (nếu có metadata)

                result = await SanPhamMediaMySql.UpdateFileNameAsync(sanPhamId, oldFileName, newFileName);
                if (result.State == EMySqlResultState.OK)
                {
                    //MyLogger.GetInstance().Info($"Updated metadata FileName: {oldFileName} → {newFileNameWithExt}");
                }
                else
                {
                    MyLogger.GetInstance().Warn($"Failed to update metadata FileName: {result.Message}");
                }
   

                result.Message = $"Đổi tên thành công: {oldFileName} → {newFileName}";
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }

            return result;
        }

        /// <summary>
        /// Đổi tên media (ảnh/video) của sản phẩm
        /// Rename tất cả versions: file gốc (nếu còn), WebP full size, WebP thumbnail
        /// </summary>
        [HttpPost]
        public async Task<string> RenameMedia(int sanPhamId, string oldFileName, string newFileNameWithoutExt)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            return JsonConvert.SerializeObject(await RenameMediaCore(sanPhamId, oldFileName, newFileNameWithoutExt));
        }

        /// <summary>
        /// Xóa media (ảnh/video) cụ thể của sản phẩm
        /// </summary>
        [HttpPost]
        public async Task<string> DeleteMedia(string sanPhamId, string fileName)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();

            try
            {
                string path = Common.GetAbsoluteSanPhamMediaFolderPath(sanPhamId);
                if (path != null)
                {

                    string ext = Path.GetExtension(fileName).ToLower();
                    string pathFileName = Path.Combine(path, fileName);
                    // Là ảnh
                    if (Common.ImageExtensions.Contains(ext))
                    {
                        string pathThumbFileName = Path.Combine(Path.GetDirectoryName(path) + Common.tail320, fileName);

                        // Xóa ảnh gốc
                        if (System.IO.File.Exists(pathFileName))
                        {
                            System.IO.File.Delete(pathFileName);
                        }

                        // Xóa ảnh 320 (thumbnail)
                        if (System.IO.File.Exists(pathThumbFileName))
                        {
                            System.IO.File.Delete(pathThumbFileName);
                        }
                    }
                    else// Là video
                    {
                        System.IO.File.Delete(pathFileName);
                    }

                    // Xóa metadata trong database (nếu có)
                    if (int.TryParse(sanPhamId, out int sanPhamIdInt))
                    {
                        MySqlResultState dbResult = await SanPhamMediaMySql.DeleteByFileNameAsync(sanPhamIdInt, fileName);
                        if (dbResult.State == EMySqlResultState.OK)
                        {
                            MyLogger.GetInstance().Info($"Deleted metadata for fileName: {fileName}");
                        }
                        else
                        {
                            MyLogger.GetInstance().Warn($"Failed to delete metadata: {dbResult.Message}");
                        }
                    }

                    result.State = EMySqlResultState.OK;
                    result.Message = "Xóa media thành công.";
                }
                else
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Không tìm thấy thư mục media.";
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }

            return JsonConvert.SerializeObject(result);
        }

        ///// <summary>
        ///// Lấy danh sách media của sản phẩm
        ///// </summary>
        //[HttpPost]
        //public async Task<string> GetMediaList(string sanPhamId)
        //{
        //    if ((await AuthentAdministratorAsync()) == null)
        //    {
        //        return JsonConvert.SerializeObject(new List<MediaFileInfo>());
        //    }

        //    List<MediaFileInfo> mediaList = new List<MediaFileInfo>();

        //    try
        //    {
        //        string path = Common.GetAbsoluteSanPhamMediaFolderPath(sanPhamId);
        //        if (path != null)
        //        {
        //            List<SanPhamMedia> listMedia = await SanPhamMediaMySql.GetListBySanPhamIdAsync(int.Parse(sanPhamId));
        //            string relativePathPrefix = Common.SanPhamMediaFolderPath + sanPhamId + "/";
        //            foreach (var obj in listMedia)
        //            {
        //                string relativePath = Common.SanPhamMediaFolderPath + sanPhamId + "/" + obj.FileName;

        //                mediaList.Add(new MediaFileInfo
        //                {
        //                    FileName = obj.FileName,
        //                    FilePath = relativePathPrefix + obj.FileName,
        //                    IsImage = obj.MediaType== "image" ? true : false
        //                });
        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        MyLogger.GetInstance().Warn(ex.ToString());
        //    }

        //    return JsonConvert.SerializeObject(mediaList);
        //}

        #region SanPhamMedia API Methods

        /// <summary>
        /// Lấy metadata (Alt text, Title, etc.) của media theo FileName
        /// </summary>
        [HttpPost]
        public async Task<string> GetMediaMetadata(int sanPhamId, string fileName)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(null);
            }

            List<SanPhamMedia> list = await SanPhamMediaMySql.GetListBySanPhamIdAsync(sanPhamId);
            SanPhamMedia media = list.FirstOrDefault(m => m.FileName == fileName);
            return JsonConvert.SerializeObject(media);
        }

        /// <summary>
        /// Lấy tất cả media metadata của sản phẩm
        /// </summary>
        [HttpPost]
        public async Task<string> GetAllMediaMetadata(int sanPhamId)
        {
            List<SanPhamMedia> list = await SanPhamMediaMySql.GetListBySanPhamIdAsync(sanPhamId);
            return JsonConvert.SerializeObject(list);
        }

        /// <summary>
        /// Thêm media metadata mới
        /// </summary>
        [HttpPost]
        public async Task<string> AddMediaMetadata()
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            Request.InputStream.Position = 0;
            string json = new StreamReader(Request.InputStream).ReadToEnd();
            SanPhamMedia media = JsonConvert.DeserializeObject<SanPhamMedia>(json);

            MySqlResultState result = await SanPhamMediaMySql.InsertAsync(media);
            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Cập nhật media metadata (Title, AltText, Description, PosterImage, DisplayOrder)
        /// </summary>
        [HttpPost]
        public async Task<string> UpdateMediaMetadata()
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            Request.InputStream.Position = 0;
            string json = new StreamReader(Request.InputStream).ReadToEnd();
            SanPhamMedia media = JsonConvert.DeserializeObject<SanPhamMedia>(json);

            MySqlResultState result = await SanPhamMediaMySql.UpdateAsync(media);
            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Cập nhật chỉ DisplayOrder của media
        /// </summary>
        [HttpPost]
        public async Task<string> UpdateMediaDisplayOrder(int? id = null, int? displayOrder = null)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            var result = new MySqlResultState();

            try
            {
                // Parse JSON body nếu không có parameters
                if (id == null || displayOrder == null)
                {
                    using (var reader = new StreamReader(Request.InputStream))
                    {
                        string body = await reader.ReadToEndAsync();
                        var jsonData = JsonConvert.DeserializeObject<Dictionary<string, object>>(body);
                        id = Convert.ToInt32(jsonData["Id"]);
                        displayOrder = Convert.ToInt32(jsonData["DisplayOrder"]);
                    }
                }

                if (!id.HasValue || !displayOrder.HasValue)
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Thiếu thông tin Id hoặc DisplayOrder";
                    return JsonConvert.SerializeObject(result);
                }

                // Update DisplayOrder
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    string sql = "UPDATE tb_san_pham_media SET DisplayOrder = @displayOrder WHERE Id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id.Value);
                        cmd.Parameters.AddWithValue("@displayOrder", displayOrder.Value);

                        int rowsAffected = await cmd.ExecuteNonQueryAsync();
                        if (rowsAffected == 0)
                        {
                            result.State = EMySqlResultState.ERROR;
                            result.Message = "Không tìm thấy media để cập nhật";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn($"UpdateMediaDisplayOrder error: {ex}");
                result.State = EMySqlResultState.EXCEPTION;
                result.Message = ex.Message;
            }

            return JsonConvert.SerializeObject(result);
        }

        #endregion

        #region SanPhamMapping API Methods

        /// <summary>
        /// Lấy tất cả sản phẩm kho (tbproducts) - load 1 lần cho filtering
        /// </summary>
        [HttpPost]
        public async Task<string> GetAllTbProducts()
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new List<TbProduct>());
            }

            List<TbProduct> list = await SanPhamMappingMySql.GetAllTbProductsAsync();
            return JsonConvert.SerializeObject(list);
        }

        /// <summary>
        /// Search sản phẩm kho (tbproducts) - dùng cho autocomplete
        /// </summary>
        [HttpPost]
        public async Task<string> SearchTbProducts(string keyword)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new List<TbProduct>());
            }

            if (string.IsNullOrWhiteSpace(keyword))
            {
                return JsonConvert.SerializeObject(new List<TbProduct>());
            }

            List<TbProduct> list = await SanPhamMappingMySql.SearchTbProductsAsync(keyword, 20);
            return JsonConvert.SerializeObject(list);
        }

        /// <summary>
        /// Lấy danh sách mapping của sản phẩm bán
        /// </summary>
        [HttpPost]
        public async Task<string> GetKhoMappingList(int sanPhamBanId)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new List<SanPhamMapping>());
            }

            List<SanPhamMapping> list = await SanPhamMappingMySql.GetListBySanPhamBanIdAsync(sanPhamBanId);
            return JsonConvert.SerializeObject(list);
        }

        /// <summary>
        /// Thêm mapping mới
        /// </summary>
        [HttpPost]
        public async Task<string> AddKhoMapping()
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            Request.InputStream.Position = 0;
            string json = new StreamReader(Request.InputStream).ReadToEnd();
            SanPhamMapping mapping = JsonConvert.DeserializeObject<SanPhamMapping>(json);

            MySqlResultState result = await SanPhamMappingMySql.InsertAsync(mapping);
            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Update số lượng của mapping
        /// </summary>
        [HttpPost]
        public async Task<string> UpdateKhoMappingQuantity(int mappingId, int quantity)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = await SanPhamMappingMySql.UpdateQuantityAsync(mappingId, quantity);
            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Xóa mapping
        /// </summary>
        [HttpPost]
        public async Task<string> DeleteKhoMapping(int mappingId)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = await SanPhamMappingMySql.DeleteAsync(mappingId);
            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Chép dữ liệu từ sản phẩm kho (tbproducts) sang sản phẩm bán (tb_san_pham)
        /// Chỉ dùng khi có đúng 1 mapping
        /// </summary>
        [HttpPost]
        public async Task<string> CopyDataFromKhoProduct(int sanPhamBanId, int sanPhamKhoId)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = await SanPhamMappingMySql.CopyDataFromKhoProductAsync(sanPhamBanId, sanPhamKhoId);
            return JsonConvert.SerializeObject(result);
        }

        private async Task<MySqlResultState> CopyImagesFromKhoProductCore(string sanPhamName,
            int sanPhamBanId, int sanPhamKhoId)
        {
            MySqlResultState result = new MySqlResultState();

            try
            {
                // 1. Lấy đường dẫn folder ảnh kho (source)
                string sourceFolder = Common.GetAbsoluteProductMediaFolderPath(sanPhamKhoId.ToString());
                if (sourceFolder == null || !Directory.Exists(sourceFolder))
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Sản phẩm kho không có ảnh để copy";
                    return result;
                }

                // 2. Xóa toàn bộ ảnh cũ của sản phẩm bán (bao gồm cả folder _320)
                string path = Common.GetAbsoluteSanPhamMediaFolderPath(sanPhamBanId.ToString());
                if (path != null)
                {
                    Common.DeleteAllMediaFileInclude320(path);
                }

                // Xóa metadata của ảnh
                await SanPhamMediaMySql.DeleteBySanPhamIdAsync(sanPhamBanId);

                // 3. Tạo folder mới cho sản phẩm bán (bao gồm cả folder _320)
                string destFolder = Common.CreateAbsoluteSanPhamMediaFolderPath(sanPhamBanId.ToString());

                // 4. Copy tất cả ảnh từ kho sang bán
                string[] sourceFiles = Directory.GetFiles(sourceFolder);
                int copiedCount = 0;

                foreach (string sourceFile in sourceFiles)
                {
                    string fileName = Path.GetFileName(sourceFile);
                    string extension = Path.GetExtension(sourceFile).ToLower();

                    // Chỉ copy ảnh (không copy video)
                    if (Common.ImageExtensions.Contains(extension))
                    {
                        // Tạo tên file mới: {slug-san-pham}-{slug-ten-file-goc}.ext
                        string newFileName = Common.GenerateImageFileName(sanPhamName, fileName);
                        string destFile = Path.Combine(destFolder, newFileName);
                        System.IO.File.Copy(sourceFile, destFile, overwrite: true);

                        //string webpImage = Common.ConvertSanPhamImageToWebP(destFile);
                        var (width, height, webpImage) = Common.ConvertSanPhamImageToWebP_Thumbnail(destFile);
                        if (width == 0 || height == 0)
                        {
                            result.State = EMySqlResultState.ERROR;
                            result.Message = $"Failed to convert image to WebP: {destFile}";
                            return result;
                        }

                        uint mediaWidth = width;
                        uint mediaHeight = height;

                        await SanPhamMediaMySql.InsertAsync(new SanPhamMedia
                        {
                            SanPhamId = sanPhamBanId,
                            //MediaType = "image", db sinh gia tri mac dinh la "image" nen khong can set
                            FileName = webpImage,
                            Title = "",
                            AltText = "",
                            Description = "",
                            PosterImage = "",
                            Width = mediaWidth,
                            Height = mediaHeight,
                            DisplayOrder = copiedCount
                        });

                        copiedCount++;
                    }
                }

                if (copiedCount == 0)
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Không tìm thấy ảnh nào để copy";
                    return result;
                }
                result.State = EMySqlResultState.OK;
                result.Message = $"Chép {copiedCount} ảnh thành công";
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
                result.State = EMySqlResultState.ERROR;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// Chép toàn bộ ảnh từ sản phẩm kho sang sản phẩm bán
        /// Không chép video
        /// Xóa ảnh/video của sản phẩm bán cũ, copy ảnh mới và sinh phiên bản 320
        /// Chỉ dùng khi có đúng 1 mapping
        /// </summary>
        [HttpPost]
        public async Task<string> CopyImagesFromKhoProduct(string sanPhamName, int sanPhamBanId, int sanPhamKhoId)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            return JsonConvert.SerializeObject(await CopyImagesFromKhoProductCore(sanPhamName, sanPhamBanId, sanPhamBanId));
        }

        public async Task<MySqlResultState> CopyCoversFromComboProductsCore(int sanPhamId, int comboId)
        {
            MySqlResultState result = new MySqlResultState();

            try
            {
                // 4. Tạo folder media cho sản phẩm combo (nếu chưa có)
                string comboFolderPath = Common.CreateAbsoluteSanPhamMediaFolderPath(sanPhamId.ToString());
                string comboThumbnailForderPath = Common.GetAbsoluteThumbnailSanPhamMediaFolderPath(sanPhamId.ToString());

                int copiedCount = 0;
                // Copy ảnh của combo
                List<string> absoComboImage = Common.GetAbsoluteComboImage(comboId.ToString());
                if (absoComboImage != null && absoComboImage.Count > 0)
                {
                    foreach (var comboImagePath in absoComboImage)
                    {
                        await AddImageFromServerFileCore(sanPhamId, copiedCount.ToString(), comboImagePath, copiedCount);
                        copiedCount++;
                    }
                }

                // 5. Lấy DisplayOrder hiện tại lớn nhất
                List<SanPhamMedia> existingMedia = await SanPhamMediaMySql.GetAllBySanPhamComboIdAsync(comboId);
                int nextDisplayOrder = await SanPhamMediaMySql.GetMaxDisplayOrderBySanPhamId(sanPhamId);
                if(nextDisplayOrder <= copiedCount)
                {
                    nextDisplayOrder = copiedCount;
                }

                List<string> copiedFrom = new List<string>();

                // Copy ảnh bìa từ mỗi sản phẩm lẻ
                foreach (var media in existingMedia)
                {
                    // Bỏ qua chính nó
                    if (media.SanPhamId == sanPhamId)
                    {
                        continue;
                    }

                    // Lấy folder ảnh của sản phẩm lẻ
                    string singleProductFolder = Common.GetAbsoluteSanPhamMediaFolderPath(media.SanPhamId.ToString());
                    string singlgThumbnailProductFolder = Common.GetAbsoluteThumbnailSanPhamMediaFolderPath(media.SanPhamId.ToString());
                    if (singleProductFolder == null || singlgThumbnailProductFolder == null)
                    {
                        continue; // Sản phẩm này không có ảnh, bỏ qua
                    }

                    // Copy ảnh
                    System.IO.File.Copy(Path.Combine(singleProductFolder, media.FileName),
                        Path.Combine(comboFolderPath, media.FileName), overwrite: true);

                    // Copy ảnh thumbnail
                    System.IO.File.Copy(Path.Combine(singlgThumbnailProductFolder, media.FileName),
                        Path.Combine(comboThumbnailForderPath, media.FileName), overwrite: true);

                    // Tạo metadata
                    result = await SanPhamMediaMySql.InsertAsync(new SanPhamMedia
                    {
                        SanPhamId = sanPhamId,
                        FileName = media.FileName,
                        Title = media.Title,
                        AltText = media.AltText,
                        Description = media.Description,
                        PosterImage = "",
                        Width = media.Width,
                        Height = media.Height,
                        DisplayOrder = ++nextDisplayOrder
                    });

                    if (result.State != EMySqlResultState.OK)
                    {
                        return result;
                    }

                    copiedCount++;
                    copiedFrom.Add(media.FileName);
                }

                if (copiedCount == 0)
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Không tìm thấy ảnh bìa nào để copy từ các sản phẩm lẻ";
                    return result;
                }

                result.State = EMySqlResultState.OK;
                result.Message = $"✓ Đã copy {copiedCount} ảnh bìa từ: {string.Join(", ", copiedFrom)}";
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
                result.State = EMySqlResultState.ERROR;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// Copy ảnh bìa từ các sản phẩm lẻ cùng combo vào sản phẩm combo
        /// Điều kiện: ShortName chứa "Combo" VÀ có ComboId
        /// Chỉ copy ảnh có tên chứa "-bia" từ sản phẩm lẻ (ShortName không chứa "Combo")
        /// </summary>
        [HttpPost]
        public async Task<string> CopyCoversFromComboProducts(
            int sanPhamId, int comboId)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }


            return JsonConvert.SerializeObject(await CopyCoversFromComboProductsCore(sanPhamId, comboId));
        }

        /// <summary>
        /// Copy sản phẩm hiện tại sang sản phẩm mới (không copy giá tiền, media, mapping, code, barcode,...)
        /// </summary>
        [HttpPost]
        public async Task<string> CopyToNewProduct(int sanPhamId)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();

            try
            {
                // 1. Load sản phẩm nguồn
                SanPham sourceSanPham = await SanPhamMySql.GetByIdAsync(sanPhamId);
                if (sourceSanPham == null)
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Không tìm thấy sản phẩm nguồn";
                    return JsonConvert.SerializeObject(result);
                }

                // 2. Tạo sản phẩm mới (copy thông tin, KHÔNG copy giá tiền và một số fields khác)
                SanPham newSanPham = new SanPham
                {
                    // KHÔNG copy: Id (auto-increment), BookCoverPrice, SalePrice, Discount, SoldQuantity, Date, URL, SEOKeyword
                    Code = null,
                    Barcode = null,
                    Name = sourceSanPham.Name + " (Copy)", // Thêm suffix để phân biệt
                    ShortName = sourceSanPham.ShortName,
                    ComboId = sourceSanPham.ComboId,
                    CategoryId = sourceSanPham.CategoryId,
                    BookCoverPrice = 0, // KHÔNG copy giá bìa
                    Author = sourceSanPham.Author,
                    Translator = sourceSanPham.Translator,
                    PublisherId = sourceSanPham.PublisherId,
                    PublishingCompany = sourceSanPham.PublishingCompany,
                    PublishingTime = sourceSanPham.PublishingTime,
                    ProductLong = sourceSanPham.ProductLong,
                    ProductWide = sourceSanPham.ProductWide,
                    ProductHigh = sourceSanPham.ProductHigh,
                    ProductWeight = sourceSanPham.ProductWeight,
                    PositionInWarehouse = sourceSanPham.PositionInWarehouse,
                    HardCover = sourceSanPham.HardCover,
                    MinAge = sourceSanPham.MinAge,
                    MaxAge = sourceSanPham.MaxAge,
                    ParentId = sourceSanPham.ParentId,
                    Republish = sourceSanPham.Republish,
                    Detail = sourceSanPham.Detail,
                    Status = ESanPhamStatus.NGUNG_KINH_DOANH, // Mặc định ngừng bán, cần mapping và tính giá
                    Quantity = 0, // Tồn kho = 0
                    PageNumber = sourceSanPham.PageNumber,
                    Discount = 0, // KHÔNG copy chiết khấu
                    SalePrice = 0, // KHÔNG copy giá bán
                    Language = sourceSanPham.Language,
                    Date = null, // Ngày tạo mới
                    SoldQuantity = null, // KHÔNG copy số lượng đã bán
                    URL = null, // KHÔNG copy URL
                    SEOKeyword = null // KHÔNG copy SEO keyword
                };

                // 3. Insert sản phẩm mới
                MySqlResultState insertResult = await SanPhamMySql.InsertAsync(newSanPham);

                if (insertResult.State == EMySqlResultState.OK)
                {
                    // newSanPham.Id đã được set trong InsertAsync
                    result.State = EMySqlResultState.OK;
                    result.Message = $"Tạo sản phẩm mới thành công (ID: {newSanPham.Id})";
                    result.myJson = newSanPham.Id; // Return new product ID
                }
                else
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Lỗi khi insert: " + insertResult.Message;
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
                result.State = EMySqlResultState.ERROR;
                result.Message = ex.Message;
            }

            return JsonConvert.SerializeObject(result);
        }

        #endregion

        #region Price Calculation API Methods

        public async Task<MySqlResultState> CalculateAndUpdateSalePriceCore(int sanPhamId)
        {
            MySqlResultState result = new MySqlResultState();
            string platform = "PLAYWITHME";
            try
            {
                // 1. Load mappings với sản phẩm kho
                var mappings = await SanPhamMappingMySql.GetListBySanPhamBanIdAsync(sanPhamId);

                if (mappings == null || mappings.Count == 0)
                {
                    // Cập nhật trạng thái sang dừng bán (ngưng bán) nếu chưa có mapping
                    await SanPhamMySql.UpdateStatusAsync(sanPhamId, ESanPhamStatus.TAM_HET_HANG);

                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Chưa có mapping sản phẩm kho. Vui lòng mapping trước khi tính giá. Sản phấm tạm thời dừng bán";
                    return result;
                }

                // 2. Load sản phẩm hiện tại
                var sanPham = await SanPhamMySql.GetByIdAsync(sanPhamId);
                if (sanPham == null)
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Không tìm thấy sản phẩm";
                    return result;
                }

                // 3. Tính tổng giá bìa và tổng giá nhập từ mapping
                int tongGiaBia = 0;
                decimal tongGiaNhap = 0;

                foreach (var mapping in mappings)
                {
                    tongGiaBia += mapping.SanPhamKhoBookCoverPrice * mapping.Quantity;
                    decimal giaNhap = mapping.SanPhamKhoBookCoverPrice * (100 - (decimal)mapping.SanPhamKhoDiscount) / 100;
                    tongGiaNhap += giaNhap * mapping.Quantity;
                }

                // 4. Tính chiết khấu thực tế từ mapping
                float chietKhauThucTe = 0;
                if (tongGiaBia > 0)
                {
                    chietKhauThucTe = (float)((tongGiaBia - tongGiaNhap) / tongGiaBia * 100);
                }

                // 5. Kiểm tra và update BookCoverPrice và Discount nếu khác
                bool needUpdate = false;
                bool bookCoverPriceChanged = (sanPham.BookCoverPrice != tongGiaBia);
                bool discountChanged = (Math.Abs(sanPham.Discount - chietKhauThucTe) > 0.1f);

                if (bookCoverPriceChanged || discountChanged)
                {
                    needUpdate = true;
                    await SanPhamMySql.UpdateBookCoverPriceAndDiscountAsync(sanPhamId, tongGiaBia, chietKhauThucTe);
                }

                // 8. Load TaxAndFee của sàn
                var taxAndFee = await TaxAndFeeMySql.GetByNameAsync(platform);

                if (taxAndFee == null)
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = $"Không tìm thấy TaxAndFee cho sàn {platform}";
                    return result;
                }

                // 9. Tính giá bán
                int salePrice = PriceCalculator.CalculateSalePrice(mappings, taxAndFee);

                if (salePrice <= 0)
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Giá bán tính được <= 0. Kiểm tra lại dữ liệu.";
                    return result;
                }

                // 10. Update SalePrice vào tb_san_pham
                result = await SanPhamMySql.UpdateSalePriceAsync(sanPhamId, salePrice);

                if (result.State == EMySqlResultState.OK)
                {
                    // 11. Trả về breakdown để hiển thị
                    var breakdown = PriceCalculator.GetPriceBreakdown(mappings, taxAndFee);

                    string updateInfo = "";
                    if (needUpdate)
                    {
                        updateInfo = $" (Đã cập nhật: Giá bìa = {tongGiaBia:N0} đ, Chiết khấu = {chietKhauThucTe:F1}%)";
                    }

                    result.State = EMySqlResultState.OK;
                    result.Message = $"Tính giá thành công! Giá bán: {salePrice:N0} đ{updateInfo}";

                    // Return thêm chi tiết
                    result.myJson = new
                    {
                        SalePrice = salePrice,
                        BookCoverPrice = tongGiaBia,
                        Discount = chietKhauThucTe,
                        Breakdown = breakdown
                    };
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
                result.State = EMySqlResultState.EXCEPTION;
                result.Message = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// Tính giá bán thực tế từ mapping sản phẩm kho + TaxAndFee
        /// </summary>
        /// <param name="sanPhamId">ID sản phẩm bán (tb_san_pham)</param>
        [HttpPost]
        public async Task<string> CalculateAndUpdateSalePrice(int sanPhamId)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            return JsonConvert.SerializeObject(await CalculateAndUpdateSalePriceCore(sanPhamId));
        }

        /// <summary>
        /// Lấy danh sách TaxAndFee (cho dropdown chọn sàn)
        /// </summary>
        [HttpGet]
        public async Task<string> GetTaxAndFeeList()
        {
            try
            {
                var list = await TaxAndFeeMySql.GetAllAsync();
                return JsonConvert.SerializeObject(new
                {
                    state = (int)EMySqlResultState.OK,
                    data = list
                });
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
                return JsonConvert.SerializeObject(new
                {
                    state = (int)EMySqlResultState.EXCEPTION,
                    message = ex.Message
                });
            }
        }

        public async Task<MySqlResultState> GenerateImageAltTextCore(int sanPhamId,
            string fileName,
            BookImageType bookImageType,
            SanPham sanPham, string apiKey)
        {
            var result = new MySqlResultState();

            try
            {
                // Xác định đường dẫn ảnh
                // - InsidePage (1): dùng ảnh lớn (cần OCR)
                // - Các loại khác: dùng thumbnail 320 (tiết kiệm chi phí)
                string imagePath;

                // Dùng ảnh lớn để OCR chính xác nếu cần
                imagePath = Common.GetAbsoluteSanPhamMediaFolderPath(sanPhamId.ToString()) + fileName;

                // Kiểm tra file tồn tại
                if (!System.IO.File.Exists(imagePath))
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = $"Không tìm thấy file ảnh: {fileName}";
                    return result;
                }

                // Lấy thông tin nhà xuất bản
                string publisherName = sanPham.PublishingCompany;

                // Xác định loại sách (bìa cứng/bìa mềm)
                string bookFormat = null;

                bookFormat = sanPham.HardCover == ESanPhamCoverType.BIA_CUNG ? "bìa cứng" : "bìa mềm";

                // Gọi Claude AI
                var aiResult = await ImageAltTextResult.GenerateImageAltTextAsync(
                    imagePath: imagePath,
                    apiKey: apiKey,
                    imageType: bookImageType,
                    bookName: sanPham.Name,
                    author: sanPham.Author,
                    bookFormat: bookFormat,
                    publisher: publisherName,
                    minAge: sanPham.MinAge,
                    maxAge: sanPham.MaxAge
                );

                // Kiểm tra lỗi
                if (aiResult.HasError)
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = aiResult.Error;
                    return result;
                }

                // Insert/Update metadata vào tb_san_pham_media
                var mediaList = await SanPhamMediaMySql.GetListBySanPhamIdAsync(sanPhamId);
                var existingMedia = mediaList.FirstOrDefault(m => m.FileName == fileName);

                if (existingMedia != null)
                {
                    // Update metadata hiện có
                    existingMedia.Title = aiResult.Title;
                    existingMedia.AltText = aiResult.AltText;
                    existingMedia.Description = aiResult.Description;
                    await SanPhamMediaMySql.UpdateTextsAsync(existingMedia);
                }

                // Trả về kết quả thành công
                result.myJson = new
                {
                    Title = aiResult.Title,
                    AltText = aiResult.AltText,
                    Description = aiResult.Description,
                    PageNumber = aiResult.PageNumber  // Chỉ có khi imageType = InsidePage
                };
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn($"GenerateImageAltTextCore error: {ex}");
                result.State = EMySqlResultState.EXCEPTION;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// Generate Title, Alt Text, Description cho ảnh sử dụng Claude AI
        /// </summary>
        [HttpPost]
        public async Task<string> GenerateImageAltText(int? sanPhamId = null,
            string fileName = null,
            int? imageType = null)
        {
            var result = new MySqlResultState();

            // Parse JSON body nếu không có parameters
            if (sanPhamId == null || fileName == null || imageType == null)
            {
                using (var reader = new StreamReader(Request.InputStream))
                {
                    string body = await reader.ReadToEndAsync();
                    var jsonData = JsonConvert.DeserializeObject<Dictionary<string, object>>(body);
                    sanPhamId = Convert.ToInt32(jsonData["sanPhamId"]);
                    fileName = jsonData["fileName"]?.ToString();
                    imageType = Convert.ToInt32(jsonData["imageType"]);
                }
            }

            // Validate parameters
            if (!sanPhamId.HasValue || string.IsNullOrEmpty(fileName) || !imageType.HasValue)
            {
                result.State = EMySqlResultState.ERROR;
                result.Message = "Thiếu thông tin: sanPhamId, fileName hoặc imageType";
                return JsonConvert.SerializeObject(result);
            }

            // Lấy thông tin sản phẩm từ database
            var sanPham = await SanPhamMySql.GetByIdAsync(sanPhamId.Value);
            if (sanPham == null)
            {
                result.State = EMySqlResultState.ERROR;
                result.Message = "Không tìm thấy sản phẩm";
                return JsonConvert.SerializeObject(result);
            }

            // Lấy API key từ Web.config
            string apiKey = System.Configuration.ConfigurationManager.AppSettings["ClaudeAIAPIKey"];
            if (string.IsNullOrEmpty(apiKey))
            {
                result.State = EMySqlResultState.ERROR;
                result.Message = "Chưa cấu hình ClaudeAIAPIKey trong Web.config";
                return JsonConvert.SerializeObject(result);
            }

            return JsonConvert.SerializeObject(await GenerateImageAltTextCore(sanPhamId.Value,
                fileName, (BookImageType)imageType.Value, sanPham, apiKey));
        }

        /// <summary>
        /// Thực hiện tất cả 5 bước trong 1 action: Chép ảnh + Tính giá + Lấy Alt Text + Đổi tên + Trạng thái
        /// NOTE: Tạm thời bỏ qua bước lấy alt text, đổi tên vì gọi API tốn tiền
        /// </summary>
        [HttpPost]
        public async Task<string> DoAllTasksInOneClick(string sanPhamName, int sanPhamBanId,
            int sanPhamKhoId, string comboName, string categoryName)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }
            MySqlResultState result = new MySqlResultState();

            // Sinh tên, tên ngắn cho sản phẩm
            if(string.IsNullOrEmpty(sanPhamName))
            {
                result = await SetNameFromComboCategoryCore(sanPhamBanId, comboName, categoryName);
                if (result.State != EMySqlResultState.OK)
                {
                    return JsonConvert.SerializeObject(result);
                }
                sanPhamName = result.Message;
            }

            int sanPhamId = sanPhamBanId;
            try
            {
                // ==================== TASK 1: Chép Ảnh ====================
                result = await CopyImagesFromKhoProductCore(sanPhamName, sanPhamBanId, sanPhamKhoId);

                if(result.State != EMySqlResultState.OK)
                {
                    return JsonConvert.SerializeObject(result);
                }

                // ==================== TASK 2: Tính Giá Bán ====================
                result = await CalculateAndUpdateSalePriceCore(sanPhamBanId);
                if (result.State != EMySqlResultState.OK)
                {
                    return JsonConvert.SerializeObject(result);
                }

                Boolean hasMoney = false;
                if (hasMoney)
                {
                    // ==================== TASK 3: Lấy Alt Text ====================
                    {
                        var mediaList = await SanPhamMediaMySql.GetListBySanPhamIdAsync(sanPhamId);
                        var imageItems = mediaList.Where(m => m.MediaType == "image").ToList();

                        if (imageItems.Count == 0)
                        {
                            result.State = EMySqlResultState.EMPTY;
                            result.Message = "Media trống";
                            return JsonConvert.SerializeObject(result);
                        }
                        else
                        {
                            var sanPham = await SanPhamMySql.GetByIdAsync(sanPhamId);
                            if (sanPham.Status == ESanPhamStatus.NGUNG_KINH_DOANH)
                            {
                                result.State = EMySqlResultState.INVALID;
                                result.Message = "Sản phẩm ngừng kinh doanh";
                                return JsonConvert.SerializeObject(result);
                            }
                            {
                                string publisherName = sanPham.PublishingCompany;
                                string bookFormat = sanPham.HardCover == ESanPhamCoverType.BIA_CUNG ? "bìa cứng" : "bìa mềm";
                                string apiKey = System.Configuration.ConfigurationManager.AppSettings["ClaudeAIAPIKey"];

                                foreach (var c in imageItems)
                                {
                                    BookImageType bookImageType = BookImageType.Cover;
                                    if (c.DisplayOrder != 0)
                                    {
                                        bookImageType = BookImageType.InsidePage;
                                    }

                                    // Lấy altext lỗi vẫn tiếp tục
                                    await GenerateImageAltTextCore(sanPhamId,
                                        c.FileName, bookImageType, sanPham, apiKey);
                                }
                            }
                        }
                    }


                    // ==================== TASK 4: Đổi Tên Ảnh ====================
                    {
                        var mediaList = await SanPhamMediaMySql.GetListBySanPhamIdAsync(sanPhamId);
                        var imageItems = mediaList.Where(m => m.MediaType == "image").ToList();

                        foreach (var media in imageItems)
                        {
                            string fileName = media.FileName;
                            string oldNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                            string newNameWithoutExt = null;

                            // ========== CASE 1: ẢNH BÌA (DisplayOrder = 0) - Remove suffix "-bia-XXX" ==========
                            if (media.DisplayOrder == 0)
                            {
                                // Pattern: -bia-[A-Za-z0-9]+$ (VD: "sach-abc-bia-xyzabc" -> "sach-abc-bia")
                                var pattern = new System.Text.RegularExpressions.Regex(@"-bia-[A-Za-z0-9]+$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                                if (pattern.IsMatch(oldNameWithoutExt))
                                {
                                    newNameWithoutExt = pattern.Replace(oldNameWithoutExt, "-bia");
                                }
                            }
                            // ========== CASE 2: ẢNH TRANG - Rename theo page number ==========
                            else if (System.Text.RegularExpressions.Regex.IsMatch(oldNameWithoutExt, @"trang-", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                            {
                                // Lấy PageNumber từ AltText
                                string pageInfo = null;
                                if (!string.IsNullOrEmpty(media.AltText))
                                {
                                    var pageMatch = System.Text.RegularExpressions.Regex.Match(media.AltText, @"trang\s+(\d+)(?:\s*-\s*(\d+))?", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                                    if (pageMatch.Success)
                                    {
                                        pageInfo = pageMatch.Groups[2].Success ? $"{pageMatch.Groups[1].Value}-{pageMatch.Groups[2].Value}" : pageMatch.Groups[1].Value;
                                    }
                                }

                                if (!string.IsNullOrEmpty(pageInfo))
                                {
                                    // Tạo tên mới: thay "trang-XXX" bằng "trang-{pageInfo}"
                                    newNameWithoutExt = System.Text.RegularExpressions.Regex.Replace(oldNameWithoutExt, @"trang-.*$", $"trang-{pageInfo}", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                                }
                            }

                            // Nếu không có gì thay đổi -> skip
                            if (string.IsNullOrEmpty(newNameWithoutExt) || newNameWithoutExt == oldNameWithoutExt)
                                continue;

                            await RenameMediaCore(sanPhamBanId, fileName, newNameWithoutExt);
                        }

                    }
                }

                // ==================== TASK 5: Cập nhật Status = 0 (Đang kinh doanh) ====================
                result = await SanPhamMySql.UpdateStatusAsync(sanPhamBanId, ESanPhamStatus.DANG_KINH_DOANH);
                if (result.State != EMySqlResultState.OK)
                {
                    return JsonConvert.SerializeObject(result);
                }

            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }

            return JsonConvert.SerializeObject(result);
        }

        #endregion
    }

    ///// <summary>
    ///// Class chứa thông tin file media
    ///// </summary>
    //public class MediaFileInfo
    //{
    //    public string FileName { get; set; }
    //    public string FilePath { get; set; }
    //    public bool IsImage { get; set; }
    //}
}
