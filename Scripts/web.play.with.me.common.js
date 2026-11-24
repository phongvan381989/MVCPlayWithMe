const DEBUG = false;
const DEBUG_ADMIN = true;
var thumbnailWidth = 150;
var thumbnailHeight = 150;
var avatarVideoHeight = 120;
var noImageThumbnailName = "NoImageThumbnail.png";
var srcNoImageThumbnail = "/Media/NoImageThumbnail.png";
var itemModelQuota = 5;
var standardShipFeeInHaNoi = 15000; // Phí ship tiêu chuẩn trong Hà Nội
var standardShipFeeOutHaNoi = 25000; // Phí ship tiêu chuẩn ngoài Hà Nội
var HaNoiCity = "Thành phố Hà Nội";
var cartKey = "cart";
var customerInforKey = "cusinfor";
var uidKey = "uid";
var visitorType = "visitorType"; // Chỉ có cookie này khi đăng nhập như người quản trị
var eAll = "ALL";
var ePlayWithMe = "PLAYWITHME";
var eManual = "MANUAL";
var eTiki = "TIKI";
var eShopee = "SHOPEE";
var eLazada = "LAZADA";
var eTikTok = "TIKTOK";
var httpsVoiBeNho = "https://voibenho.com";
var titleVoiBeNho = "Tiệm sách Voi bé nhỏ";

var intAll = -1;
var intPlayWithMe = 0;
var intTiki = 1;
var intShopee = 2;
var intLazada = 3;
var intTikTok = 4;
var intManual = 5;
var packedOrderStatusInWarehouse = "Đã Đóng";
var returnedOrderStatusInWarehouse = "Đã Hoàn";
var bookedOrderStatusInWarehouse = "Giữ Chỗ";
var unbookedOrderStatusInWarehouse = "Hủy Giữ Chỗ";
var orderStatusToConfirmReceive = "Xuất Hóa Đơn";
var dontexistOrderStatusInWarehouse = "Chưa Tồn Tại";
var MediaFolderPath = "/Media"
var sanPhamMediaFolderPath = MediaFolderPath + "/SanPham/";
var productMediaFolderPath = MediaFolderPath + "/Product/";

var tikiConstDiscount = 5;

var messageRetryLater = "Vui lòng thử lại sau.";

// ========================================
// LOCALSTORAGE CACHE UTILITIES
// ========================================

function SetCache(cacheKey, data) {
    try {
        const cacheData = {
            data: data
        };

        localStorage.setItem(cacheKey, JSON.stringify(cacheData));

        if (DEBUG_ADMIN) {
            const sizeKB = (JSON.stringify(cacheData).length / 1024).toFixed(2);
            console.log(`✅ Cached: ${cacheKey} (${sizeKB} KB)`);
        }

        return true;
    } catch (e) {
        console.error("❌ Cannot save to localStorage:", e.message);
        // localStorage full hoặc bị block (private mode)
        return false;
    }
}

function GetCache(cacheKey) {
    try {
        const cached = localStorage.getItem(cacheKey);
        if (!cached) return null;

        const cacheData = JSON.parse(cached);

        if (DEBUG_ADMIN) {
            console.log(`✅ Cache hit: ${cacheKey}`);
        }

        return cacheData.data;
    } catch (e) {
        console.error("❌ Get cache error:", e.message);
        // Corrupted cache → remove it
        localStorage.removeItem(cacheKey);
        return null;
    }
}

function ClearCache(cacheKey) {
    localStorage.removeItem(cacheKey);
    if (DEBUG_ADMIN) console.log(`🗑️ Cleared cache: ${cacheKey}`);
}

function ClearAllVBNCache() {
    const keys = Object.keys(localStorage);
    let count = 0;

    keys.forEach(key => {
        if (key.startsWith('vbn_cache_')) {
            localStorage.removeItem(key);
            count++;
        }
    });

    if (DEBUG_ADMIN) console.log(`🗑️ Cleared ${count} cache entries`);
    return count;
}

// Backward compatibility alias
function ClearAllSanPhamCache() {
    return ClearAllVBNCache();
}

// Debug: Hiển thị tất cả cache
function ShowCacheStatus() {
    console.log("=== VBN Cache Status ===");

    const keys = Object.keys(localStorage);
    let totalSize = 0;

    keys.forEach(key => {
        if (key.startsWith('vbn_cache_')) {
            const value = localStorage.getItem(key);
            const sizeKB = (value.length / 1024).toFixed(2);
            totalSize += value.length;

            try {
                const cacheData = JSON.parse(value);

                console.log(`${key}:`);
                console.log(`  Size: ${sizeKB} KB`);
                console.log(`  Items: ${Array.isArray(cacheData.data) ? cacheData.data.length : 'N/A'}`);
            } catch (e) {
                console.log(`${key}: ❌ Corrupted`);
            }
        }
    });

    const totalKB = (totalSize / 1024).toFixed(2);
    const totalMB = (totalSize / 1024 / 1024).toFixed(2);
    const percentUsed = ((totalSize / (5 * 1024 * 1024)) * 100).toFixed(1);

    console.log(`\n📊 Total cache size: ${totalKB} KB (${totalMB} MB)`);
    console.log(`📊 localStorage used: ${percentUsed}% of 5 MB`);
}

// Làm mới tất cả cached data (gọi khi click nút Refresh)
// CHỈ cập nhật cache, KHÔNG render HTML → phải F5 để load data mới
async function RefreshAllCachedData() {
    if (!confirm('Làm mới TẤT CẢ danh sách từ server?\n\n(Combo, Category, Publisher, Author, Translator, Product Names, Publishing Company)\n\nSau khi làm mới, vui lòng F5 trang để tải dữ liệu mới.')) {
        return;
    }

    try {
        // Xóa tất cả cache
        const clearedCount = ClearAllVBNCache();
        console.log(`🗑️ Cleared ${clearedCount} cache entries`);

        // Chỉ load data vào cache, KHÔNG render HTML
        await FetchListCombo(true);
        await FetchListCategory(true);
        await FetchListPublisher(true);
        await FetchListPublishingCompany(true);
        await FetchListProductName(true);
        await FetchListAuthor(true);
        await FetchListTranslator(true);

        alert('✅ Đã làm mới cache!\n\nVui lòng F5 trang để tải dữ liệu mới.');
    } catch (error) {
        alert('❌ Lỗi khi làm mới: ' + error.message);
        console.error(error);
    }
}

function isEmptyOrSpaces(str) {
    return str == null || str.match(/^[ |	]*$/) !== null;
}

function GetExtensionOfFileName(fileName) {
    var fileExt = fileName.split('.').pop();
    return fileExt;
}

function CheckValidateEmail(email) {
    return email.match(
        /^(([^<>()[\]\\.,;:\s@\"]+(\.[^<>()[\]\\.,;:\s@\"]+)*)|(\".+\"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/
    );
}

function ValidatePositiveIntegerNumber(ele) {
    if (ele.value < 0)
        ele.value = 0;
}

// Có thể dùng SDT, Email hoặc tên đăng nhập làm tên tài khoản
function CheckUserNameValid(userName) {
    if (isEmptyOrSpaces(userName)) {
        return '{"isValid":false, "message":"Tên đăng nhâp không chính xác."}';
    }
    let length = userName.length;
    {
        // Nếu là SDT thì độ dài = 10 với số di động, 11 với số cố định
        let pattern = /[^0-9]/g;
        let result = userName.match(pattern);
        if (result === null) {
            if (length < 10) {
                return '{"isValid":false, "message":"Số điện thoại quá ngắn."}'
            }
            else if (length > 12) {
                return '{"isValid":false, "message":"Số điện thoại quá dài."}'
            }
            else {
                return '{"isValid":true, "message":"SDT"}'
            }
        }
    }
    {
        // Nếu là Email thì độ dài < 200
        if (CheckValidateEmail(userName)) {
            if (length > 200) {
                return '{"isValid":false, "message":"Email dài hơn 200 ký tự."}'
            }
            else {
                return '{"isValid":true, "message":"Email"}'
            }
        }
    }

    {
        // Nếu là tên đăng nhập thì độ dài < 50
        let pattern = /[^0-9a-zA-Z]/g;
        let result = userName.match(pattern);
        if (result !== null) {
            return '{"isValid":false, "message":"Tên đăng nhập chỉ chứa 0-9, a-z, A-Z."}';
        }
        if (length > 200) {
            return '{"isValid":false, "message":"Tên đăng nhập dài hơn 50 ký tự."}'
        }
        else {
            return '{"isValid":true, "message":"userName"}'
        }
    }

    return '{"isValid":false, "message":"Tên đăng nhập không đúng."}'
}

/**
 * Gán giá trị ngày theo giờ địa phương cho thẻ input[type="date"]
 * @param {string} elementId - ID của thẻ input
 * @param {Date} [date=new Date()] - Đối tượng Date cần gán (mặc định là ngày giờ hiện tại)
 */
function SetLocalDateInput(inputElement, date = new Date()) {
    let year = date.getFullYear();
    let month = String(date.getMonth() + 1).padStart(2, '0'); // Tháng từ 0-11
    let day = String(date.getDate()).padStart(2, '0');

    let localDateString = `${year}-${month}-${day}`;

    if (inputElement) {
        inputElement.value = localDateString;
    } else {
        console.warn(`Không tìm thấy phần tử với ID là: ${elementId}`);
    }
}

// Check SDT di động hợp lệ
/**
 * Validate số điện thoại Việt Nam (10 số)
 *
 * Đầu số hợp lệ:
 * - Viettel: 032-039, 086, 096, 097, 098
 * - Vinaphone: 052, 056, 058, 081-085, 088, 091, 094
 * - Mobifone: 070, 076-079, 089, 090, 093
 * - Vietnamobile: 055, 059, 092
 * - Gmobile: 099
 *
 * @param {string} sdt - Số điện thoại cần validate
 * @returns {boolean} true nếu hợp lệ, false nếu không
 */
function CheckValidSDT(sdt) {
    // Regex chuẩn: 3 số đầu (đầu số) + 7 số sau = 10 số
    // ^ = bắt đầu chuỗi, $ = kết thúc chuỗi (không cho ký tự thừa)
    const pattern = /^(032|033|034|035|036|037|038|039|052|055|056|058|059|070|076|077|078|079|081|082|083|084|085|086|088|089|090|091|092|093|094|096|097|098|099)[0-9]{7}$/;

    return pattern.test(sdt);
}

function IsValidString(str) {
    return typeof str === 'string' && str.trim() !== '';
}

// Parse integer hoặc trả về default value nếu empty/null
function parseIntOrDefault(val, defaultValue = 0) {
    const trimmed = val?.trim();
    return trimmed ? parseInt(trimmed) : defaultValue;
}

// Parse float hoặc trả về default value nếu empty/null
function parseFloatOrDefault(val, defaultValue = 0) {
    const trimmed = val?.trim();
    return trimmed ? parseFloat(trimmed) : defaultValue;
}

// Parse integer hoặc trả về null nếu empty/null
function parseIntOrNull(val) {
    const trimmed = val?.trim();
    return trimmed ? parseInt(trimmed) : null;
}

// POST request với JSON data, trả về response text
async function PostJSON(url, data) {
    // if (DEBUG_ADMIN) {
    //     let jsonData = JSON.stringify(data);
    //     console.log("PostJSON request:", { url: url, data:jsonData });
    // }
    const response = await fetch(url, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(data)
    });
    let responseText = await response.text();
    // if (DEBUG_ADMIN) {
    //     console.log("PostJSON " + url + " responseText: " + responseText);
    // }
    return responseText;
}

// Check mã sản phẩm hợp lệ bắt đầu 89, dài 13
// 89..., VD: 8938519861794
function CheckValidProductCode(code) {
    let pattern = /((89)+([0-9]{11})\b)/g;
    if (!pattern.test(code)) {
        return false;
    }

    return true;
}

// Check isbn sản phẩm hợp lệ bắt đầu 978604, dài 13
// 978604..., VD: 9786046546948
function CheckValidProductISBN(code) {
    let pattern = /((978604)+([0-9]{7})\b)/g;
    if (!pattern.test(code)) {
        return false;
    }

    return true;

}

function CheckPassWordValid(passWord, repassWord) {
    if (passWord !== repassWord) {
        return '{"isValid":false, "message":"Nhập lại mật khẩu không chính xác."}';
    }
    if (isEmptyOrSpaces(passWord)) {
        return '{"isValid":false, "message":"Mật khẩu không để ký tự trắng."}';
    }
    //let length = passWord.length;
    //if (length < 8) {
    //    return '{"isValid":false, "message":"Mật khẩu ít hơn 8 ký tự."}';
    //}

    //if (!passWord.match(/[a-zA-Z]/)) {
    //    return '{"isValid":false, "message":"Mật khẩu cần chứa ít nhất 1 ký tự trong a-zA-Z."}';
    //}
    //if (!passWord.match(/[0-9]/)) {
    //    return '{"isValid":false, "message":"Mật khẩu cần chứa ít nhất 1 ký tự số."}';
    //}
    //if (!passWord.match(/[!@#$%^&*]/)) {
    //    return '{"isValid":false, "message":"Mật khẩu cần chứa ít nhất 1 ký tự đặc biệt !@#$%^&*."}';
    //}
    return '{"isValid":true, "message":"Mật khẩu ok"}';
}

function DeleteCookie(name) {
    document.cookie = name + '=; Path=/; Expires=Thu, 01 Jan 1970 00:00:01 GMT;';
}

function GetCookie(cname) {
    let name = cname + "=";
    let decodedCookie = decodeURIComponent(document.cookie);
    // if (DEBUG) {
    //     console.log("GetCookie decodedCookie: " + decodedCookie);
    // }
    let ca = decodedCookie.split(';');
    let cookie = "";
    for (let i = 0; i < ca.length; i++) {
        let c = ca[i];
        while (c.charAt(0) == ' ') {
            c = c.substring(1);
        }
        if (c.indexOf(name) == 0) {
            cookie = c.substring(name.length, c.length);
            break;
        }
    }

    return cookie;
}

function SetCookie(name, value, days) {
    var expires = "";
    if (days) {
        var date = new Date();
        date.setTime(date.getTime() + (days * 24 * 60 * 60 * 1000));
        expires = "; expires=" + date.toUTCString();
    }
    document.cookie = name + "=" + (value || "") + expires + "; path=/";
}

// Kiểm tra 1 string có trong datalist
function CheckExistInDatalist(str, datalistId) {
    const x = document.getElementById(datalistId);
    const y = x.getElementsByTagName("option");
    for (let i = 0; i < y.length; i++) {
        if (y[i].value == str) {
            return true;
        }
    }

    return false;
}

// Kiểm tra 1 string có trong barcode datalist
// str có dạng: -12345-, 12345, -12345, 12345-, -123456-78910-
function CheckExistInBarcodeDatalist(str, datalistId) {
    // Bỏ - ở đầu và cuối str
    let newstr = str.replace(/-/g, " ").trim();
    const myArr = newstr.split(" ");
    const x = document.getElementById(datalistId);
    const y = x.getElementsByTagName("option");
    for (let i = 0; i < y.length; i++) {
        for (let j = 0; j < myArr.length; j++) {
            if (y[i].value.includes("-" + myArr[j] + "-"))
                return true;
        }
    }

    return false;
}

function CheckStatusResponse(responseText) {
    const obj = JSON.parse(responseText);
    if (obj == null)
        return false;

    if (obj.State == 0)
        return true;

    return false;
}

// responseText là 1 đối tượng result
// Thành công thông báo alert, lỗi thông báo modal
// isShowAlert: false/null thì không cần click vào aleart
function CheckStatusResponseAndShowPrompt(responseText, messageOk, messageError, isShowAlert) {
    const obj = JSON.parse(responseText);

    let isOk = true;
    if (obj == null) {
        isOk = false;
    }
    else {
        if (obj.State != 0) {
            isOk = false;
        }
    }
    if (isOk) {
        if (isShowAlert === null || isShowAlert === true) {
            alert(messageOk);
        }
    }
    else {
        if (obj == null) {
            CreateMustClickOkModal(messageError + ". Server trả về null.", null);
        }
        else {
            CreateMustClickOkModal(messageError + " " + obj.Message, null);
        }
    }

    return isOk;
}

// str: text cần check
// id của <p> hiển thị kết quả nếu text empty or space
function CheckIsEmptyOrSpacesAndShowResult(str, strResult) {
    if (isEmptyOrSpaces(str)) {
        CreateMustClickOkModal(strResult, null);
        return true;
    }

    return false;
}

// Lấy dữ liệu attribute data-id từ giá trị text đầu vào
// datalistId: id của <datalist>
// dataIdAttributeName: attribute data-id
// str: giá trị text đầu vào
function GetDataFromDatalist(datalistId, dataIdAttributeName, str)
{
    //if (DEBUG) {
    //    console.log("GetDataFromDatalist CALL value: " + str);
    //}
    let option = document.getElementById(datalistId).options;
    if (option === null) {
        return null;
    }

    let length = option.length;
    for (let i = 0; i < length; i++) {
        if (option.item(i).value === str) {
            if (DEBUG) {
                console.log(option.item(i).getAttribute(dataIdAttributeName));
            }
            return parseInt(option.item(i).getAttribute(dataIdAttributeName));
        }
    }
    return null;
}

// Lấy dữ liệu attribute data-id của publisher list
// str: giá trị text đầu vào
function GetDataIdFromPublisherDatalist(str)
{
    return GetDataFromDatalist("list-Publisher", "data-id", str);
}

// Lấy dữ liệu attribute data-id của combo list
// str: giá trị text đầu vào
function GetDataIdFromComboDatalist(str) {
    return GetDataFromDatalist("list-combo", "data-id", str);
}

// Lấy dữ liệu attribute data-id của category list
// str: giá trị text đầu vào
function GetDataIdFromCategoryDatalist(str) {
    return GetDataFromDatalist("list-category", "data-id", str);
}

// Lấy dữ liệu attribute data-id của sản phẩm cha list
// str: giá trị text đầu vào
function GetDataIdFromProductNameDatalist(str) {
    return GetDataFromDatalist("list-product-name", "data-id", str);
}

// Lấy dữ liệu attribute data-id của sản phẩm list
// str: giá trị text đầu vào
function GetDataIdFromParentlist(str) {
    return GetDataFromDatalist("list-parent", "data-id", str);
}

function RequestHttpPost(onloadFunc, searchParams, url) {
    const xhttp = new XMLHttpRequest();
    xhttp.onload = onloadFunc;

    xhttp.open("POST", url);
    xhttp.setRequestHeader("Content-type", "application/x-www-form-urlencoded");
    xhttp.send(searchParams.toString());
}

function RequestHttpPostPromise(searchParams, url) {
    return new Promise(function (resolve, reject) {
        const xhttp = new XMLHttpRequest();
        xhttp.onload = function () {
            if (this.readyState == 4 && this.status == 200) {
                if (DEBUG) {
                    console.log(this.responseText);
                }
                resolve(this);
            }
            else {
                reject("Lỗi HTTP: (Status: " + this.status + ") (StatusText: " + this.statusText + ") (responseText: " + this.responseText + ")");
            }
        };
        xhttp.onerror = function () {
            reject("Network Error or Connection Refused (Status: " + this.status + ") (StatusText: " + this.statusText + ") ");
        }

        if (DEBUG) {
            let lastQuery = url + "?" + searchParams.toString();
            console.log(lastQuery);
        }
        xhttp.open("POST", url);
        xhttp.setRequestHeader("Content-type", "application/x-www-form-urlencoded");
        xhttp.send(searchParams.toString());
    });
}

function RequestHttpPotstPromiseUploadFile(file, url) {
    return new Promise(function (resolve, reject) {
        const xhttp = new XMLHttpRequest();
        xhttp.onload = function () {
            if (this.readyState == 4 && this.status == 200) {
                if (DEBUG) {
                    console.log(this.responseText);
                }
                resolve(this);
            }
        };
        xhttp.onerror = function () {
            reject(this.statusText);
        }

        if (DEBUG_ADMIN) {
            console.log(url);
        }
        xhttp.open("POST", url);
        xhttp.setRequestHeader("Content-Type", "multipart/form-data");
        xhttp.send(file);
    });
}

function RequestHttpPostUpFilePromise(xhttp, url, file) {
    if (DEBUG_ADMIN) {
        console.log(url);
    }
    return new Promise(function (resolve, reject) {
        xhttp.onload = function () {
            if (this.readyState == 4 && this.status == 200) {
                if (DEBUG) {
                    console.log(this.responseText);
                }
                resolve(this);
            }
        };
        xhttp.onerror = function () {
            reject(this.statusText)
        };

        xhttp.send(file);
    });
}

function RequestHttpGet(onloadFunc, searchParams, query) {
    const xhttp = new XMLHttpRequest();
    xhttp.onload = onloadFunc;

    let lastQuery = query + "?" + searchParams.toString();
    //if (DEBUG) {
    //    console.log(lastQuery);
    //}
    xhttp.open("GET", lastQuery);
    xhttp.send();
}

function RequestHttpGetPromise(searchParams, url) {
    return new Promise(function (resolve, reject) {
        const xhttp = new XMLHttpRequest();
        xhttp.onload = function () {
            if (this.readyState == 4 && this.status == 200) {
                if (DEBUG) {
                    console.log(this.responseText);
                }
                resolve(this);
            }
        };
        xhttp.onerror = function () {
            reject(this.statusText);
        }

        let lastQuery = url + "?" + searchParams.toString();
        if (DEBUG_ADMIN) {
            console.log(lastQuery);
        }
        xhttp.open("GET", lastQuery);
        xhttp.send();
    });
}

// Nếu input trống, ta lấy theo giá trị mặc định
function GetValueInputById(id, defaultValue) {
    let value = document.getElementById(id).value;
    if (isEmptyOrSpaces(value)) {
        value = defaultValue;
    }

    return value;
}

// Nếu input type number trống, ta lấy theo giá trị mặc định
function GetFloatValueFromInputTypeNumberById(id, defaultValue) {
    let inputElement = document.getElementById(id);
    let value = inputElement.value.trim(); // Lấy giá trị và loại bỏ khoảng trắng
    let number = value ? parseFloat(value) : defaultValue; // Nếu trống thì lấy 10

    return number;
}

function Sleep(ms) {
    return new Promise(resolve => setTimeout(resolve, ms));
}

//// Nếu input type number trống, ta lấy giá trị mặc định -1
//function GetValueOfNumberInputByIdAndSetURLSearchParams(id, searchParams) {
//    let value = document.getElementById(id).value;
//    if (isEmptyOrSpaces(value)) {
//        value = -1;
//    }

//    return value;
//}

// Check xem element có đang focus
function CheckFocus(id) {
    let dummyEl = document.getElementById(id);
    // check for focus
    let isFocused = (document.activeElement === dummyEl);

    return isFocused;
}

// Xóa tất cả dữ liệu của bảng, để lại dòng đầu tiên chứa tên cột
function DeleteRowsExcludeHead(table) {
    let rows = table.rows;
    if (rows == null)
        return;
    let length = rows.length;
    for (let i = length - 1; i > 0; i--) {
        table.deleteRow(i);
    }
}

// reload and scroll to top
async function ReloadAndScrollToTop() {
    window.scrollTo(0, 0);
    await Sleep(1000);
    window.location.reload();
}

function TopFunction() {
    //if (DEBUG) {
    //    console.log("TopFunction CALL");
    //}
    document.body.scrollTop = 0;
    document.documentElement.scrollTop = 0;
}

// Thêm nút xóa bên cạnh image/video trong <li>
function AddDeleteButton(li) {
    // Thêm nút xóa ảnh bên cạnh
    var btn = document.createElement("BUTTON");
    var btnContent = document.createTextNode("Xóa");
    btn.onclick = function () {
        this.parentElement.remove();
    }
    btn.appendChild(btnContent);
    li.appendChild(btn);
}

// Hiển thị vòng tròn đợi thao tác thực hiện xong
function ShowCircleLoader() {
    // add vào body tag
    let circleLoader = document.createElement("div");
    circleLoader.id = "circle-loader";
    document.getElementsByTagName("body")[0].appendChild(circleLoader);
}

function RemoveCircleLoader() {
    if (document.getElementById("circle-loader"))
        document.getElementById("circle-loader").remove();
}

// Kiểm tra value chỉ gồm chữ số
function IsNumeric(value) {
    let isnum = /^\d+$/.test(value);
    return isnum;
}

// Nếu input chưa nhập, hoặc nhập không phải số tự nhiên, số tự nhiên âm thì set giá trị là 0
function ConvertToInt(value) {
    if (value.trim() === "" || isNaN(value)) {
        return 0;
    }

    let i = parseInt(value, 10);
    if (i < 0) {
        i = 0;
    }

    return i;
}

// Convert số tiền sang text dạng: 123,456,700 hoặc -123,456,700
function ConvertMoneyToText(money) {
    // ✅ Dùng toLocaleString() - đơn giản, chuẩn quốc tế, handle mọi số lớn
    // Tự động thêm dấu phẩy mỗi 3 chữ số từ phải sang trái
    return money.toLocaleString('en-US');
}

// Convert số tiền sang text dạng: ₫123,456,700
function ConvertMoneyToTextWithIcon(money) {
    let text = ConvertMoneyToText(money);
    return text + "đ";
}

// Convert text dạng: 123,456,700 sang số tiền
function ConvertTextToMoney(text) {
    let textMoney = "";
    let length = text.length;
    for (let i = length - 1; i >= 0; i--) {
        if (text.charAt(i).localeCompare(",") != 0) {
            textMoney = text.charAt(i) + textMoney;
        }
    }

    return ConvertToInt(textMoney);
}

function ConvertIntToPixel(value) {
    return value.toString() + "px";
}

function GetSanPhamMediaUrl(sanPhamId, fileName) {
    return sanPhamMediaFolderPath + `${sanPhamId}/${fileName}`;
}

function GetV320ProductFirstMediaUrl(id) {
    return productMediaFolderPath + `${id}/first_320.jpg`;
}

// Từ src ảnh lấy được src phiên bản 320
// /Media/Item/578/2.jpg =>/Media/Item/578_320/2.jpg
function Get320VersionOfImageSrc(src) {
    // Nếu đã là phiên bản 320 bỏ qua
    if (src.includes("_320")) {
        return src;
    }
    // Nếu là NoImageThumbnail.png bỏ qua
    if (src.includes("NoImageThumbnail")) {
        return src;
    }

    let filename = src.replace(/^.*[\\/]/, '');

    let lastIndex = src.lastIndexOf(filename);

    // Lấy extension từ filename (handle cả trường hợp có nhiều dấu chấm: "image.backup.jpg")
    let dotIndex = filename.lastIndexOf(".");
    let nameWithoutExt = dotIndex > 0 ? filename.substring(0, dotIndex) : filename;
    let ext = dotIndex > 0 ? filename.substring(dotIndex + 1).toLowerCase() : "";

    // Nếu đuôi file không phải png/jpg/webp → mặc định là .jpg
    let newFileName = filename;
    if (ext !== "png" && ext !== "jpg" && ext !== "webp") {
        newFileName = nameWithoutExt + ".jpg";
    }

    let newSrc = src.substring(0, lastIndex - 1) + "_320/" + newFileName;
    return newSrc;
}

//  Set dữ liệu cho tag nếu có list-publishing-time
function SetListPublishingTime() {
    let ele = document.getElementById("list-publishing-time");
    const d = new Date();
    let year = d.getFullYear();
    let option = null;
    for (let i = 0; i < 10; i++) {
        option = document.createElement("option");
        option.text = year - i;
        ele.appendChild(option);
    }
}

// Tạo modal, bắt buộc phải click button ok để tắt modal
// text tham số hiển thị thông báo của modal
//<div class='my-modal-must-click-ok'>
//    <div class='modal-content-selected'>
//        <div class='alert-popup-message'>
//        </div>
//        <div>
//            <div class='div-modal-must-click-ok' onclick='CloseModalMustClickOk()'>OK</div>
//        </div>
//    </div>
//</div>
async function CreateMustClickOkModal(text, okFunction) {
    return new Promise((resolve, reject) => {
        let container = document.createElement("div");
        container.className = "container-my-modal-must-click-ok";
        container.innerHTML = "<div tabindex='0' class='my-modal-must-click-ok'><div class='modal-content-selected'><div class='alert-popup-message'></div><div><div class='div-modal-must-click-ok'>OK</div></div></div></div>";
        container.getElementsByClassName("alert-popup-message")[0].innerHTML = text;
        container.getElementsByClassName("div-modal-must-click-ok")[0].addEventListener("click", function () {
            document.getElementsByClassName("container-my-modal-must-click-ok")[0].remove();
            if (okFunction != null) {
                okFunction();
            }
            resolve("");
        });
        document.getElementsByTagName("body")[0].appendChild(container);
        document.getElementsByClassName("my-modal-must-click-ok")[0].focus();
    });
}

// Lấy được obj từ danh sách obj thỏa obj.id = id
function GetObjFromListAndId(id, list) {
    let obj = null;
    for (let i = 0; i < list.length; i++) {
        if (list[i].id == id) {
            obj = list[i];
            break;
        }
    }
    return obj;
}
// Trả về định dạng giống truy vấn httpPost
function GetEasyPromise() {
    return new Promise(function (resolve, reject) {
        let obj = { responseText: '{"State":0, "Message":""}' };
        resolve(obj);
    });
}

// Check khách vô danh
// Chưa đăng nhập trả về true, ngược lại false
function CheckAnonymousCustomer() {
    let cookie = GetCookie(uidKey);
    // if (DEBUG) {
    //     console.log("CheckAnonymousCustomer CALL cookie = " + cookie);
    // }
    if (isEmptyOrSpaces(cookie)) {
        return true;
    }

    return false;
}

function CheckIsCustomer() {
    let visTypeCookie = GetCookie(visitorType);
    if (isEmptyOrSpaces(visTypeCookie)) {
        return true;
    }

    return false;
}

// Check khách vô danh
// Chưa đăng nhập trả về true, ngược lại false
async function CheckAnonymousCustomerFromServer() {
    const searchParams = new URLSearchParams();
    let query = "/Customer/CheckUidCookieValid";

    return await RequestHttpPostPromise(searchParams, query);
}

// Đăng xuất khỏi tài khoản
async function Logout() {
    const searchParams = new URLSearchParams();
    let query = "/Customer/Logout";

    await RequestHttpPostPromise(searchParams, query);

    // Uidkey được xóa từ phía server
    // Quay về trang chủ
    window.location.href = "/Home/Search";

}

// Tạo thẻ con của dropdown-content, hiển thị hành động tương ứng trên
// menu Tài Khoản góc trên phải màn hình
function CreateChildOfAccountElement(parrent, func, title) {
    let childDiv = document.createElement("div");
    childDiv.className = "remove-underline-container";

    let childA = document.createElement("a");
    childA.className = "remove-underline";
    childA.href = "javascript:void(0);";
    childA.title = title;
    childA.innerHTML = title;
    if (func != null) {
        childA.onclick = function () { func(); };
    }

    childDiv.appendChild(childA);
    parrent.appendChild(childDiv);
}

// Tạo thẻ con của dropdown-content, hiển thị hành động tương ứng trên
// menu Tài Khoản góc trên phải màn hình
function CreateChildOfAccountElementV2(parrent, href, title) {
    let childDiv = document.createElement("div");
    childDiv.className = "remove-underline-container";

    let childA = document.createElement("a");
    childA.className = "remove-underline";
    childA.href = href;
    childA.title = title;
    childA.innerHTML = title;

    childDiv.appendChild(childA);
    parrent.appendChild(childDiv);
}

// Tạo img tag
function CreateImageElement(/*width, height, */src, className) {
    let img = document.createElement("img");
    img.src = src;
    img.className = className;
    //img.height = height;
    //img.width = width;
    return img;
}

// Lấy được giá trị của tham số từ url và tên tham số
function GetValueFromUrlName(name) {
    const urlParams = new URLSearchParams(window.location.search);
    return urlParams.get(name);
}

// Từ url có ..../... -id hoặc ..../id code javascript lấy id
function GetIdFromCurrentSlugIdUrl() {
    // 1. Tách chuỗi theo dấu gạch chéo '/' và lấy phần tử cuối cùng
    const lastPart = window.location.href.split('/').pop();

    // 2. Tách tiếp theo dấu gạch nối '-' và lấy phần tử cuối cùng (chứa ID)
    const id = lastPart.split('-').pop();

    return id;
}

// Về trang chính
function GoHomePage() {
    //if (!window.location.href.toUpperCase().includes("/Home/Search".toUpperCase())) {
        window.location.href = "/";
    //}
}

function MouseEnterDropdownContentOfTopAccount() {
    let drop = document.getElementsByClassName("dropdown-content")[0];
    drop.style.display = "block";
}

function MouseLeaveDropdownContentOfTopAccount() {
    let drop = document.getElementsByClassName("dropdown-content")[0];
    drop.style.display = "none";
}

function ClickShowDropdownContentOfTopAccount() {
    let drop = document.getElementsByClassName("dropdown-content")[0];
    drop.style.display = "block";
}

function GoMyCart() {
    window.location.href = "/Home/Cart";
}

async function AuthenFail() {

    await CreateMustClickOkModal("Xác thực người dùng thất bại.", null);

    // Quay về trang chủ
    window.location.href = "/Home/Search";
}

// ele là <datalist>
// list là danh sách dữ liệu có cấu trúc: id, name
function SetDataListOfIdName(ele, list) {

    if (ele == null || list == null) {
        return;
    }

    if (ele != null) {
        ele.innerHTML = "";
    }

    let length = list.length;
    let option = null;
    for (let i = 0; i < length; i++) {
        option = document.createElement("option");
        option.setAttribute("data-id", list[i].id);
        option.value = list[i].name;
        ele.appendChild(option);
    }
}

// ele là <datalist>
// List<string>
function SetDataListOfString(ele, list) {
    if (ele == null || list == null)
        return;

    let length = list.length;
    let option = null;
    for (let i = 0; i < length; i++) {
        option = document.createElement("option");
        option.text = list[i];
        ele.appendChild(option);
    }
}

// ========================================
// DATA LAYER - Fetch functions (không phụ thuộc HTML)
// ========================================

async function FetchListProductName(forceRefresh = false) {
    const cacheKey = 'vbn_cache_productnames';

    if (forceRefresh) {
        ClearCache(cacheKey);
    }

    if (!forceRefresh) {
        const cachedData = GetCache(cacheKey);
        if (cachedData) {
            if (DEBUG_ADMIN) console.log("📦 Loaded from cache: ProductNames");
            return cachedData;
        }
    }

    if (DEBUG_ADMIN) console.log("🌐 Loading from server: ProductNames");

    const searchParams = new URLSearchParams();
    let query = "/Product/GetListProductName";

    let responseDB = await RequestHttpPostPromise(searchParams, query);
    if (responseDB.responseText != "null") {
        const list = JSON.parse(responseDB.responseText);
        SetCache(cacheKey, list);
        return list;
    }

    return null;
}

// ========================================
// UI LAYER - Render functions (backward compatible)
// ========================================

async function GetListProductName(forceRefresh = false) {
    const elementId = 'product-name-id';
    const datalistId = 'list-product-name';

    if (document.getElementById(elementId) == null) {
        return;
    }

    document.getElementById(elementId).disabled = true;

    const list = await FetchListProductName(forceRefresh);

    if (list) {
        let ele = document.getElementById(datalistId);
        SetDataListOfIdName(ele, list);
    }

    document.getElementById(elementId).disabled = false;
}

async function FetchListCombo(forceRefresh = false) {
    const cacheKey = 'vbn_cache_combos';

    if (forceRefresh) {
        ClearCache(cacheKey);
    }

    if (!forceRefresh) {
        const cachedData = GetCache(cacheKey);
        if (cachedData) {
            if (DEBUG_ADMIN) console.log("📦 Loaded from cache: Combos");
            return cachedData;
        }
    }

    if (DEBUG_ADMIN) console.log("🌐 Loading from server: Combos");

    const searchParams = new URLSearchParams();
    let query = "/Combo/GetActiveListCombo";

    let responseDB = await RequestHttpPostPromise(searchParams, query);
    if (responseDB.responseText != "null") {
        const fullList = JSON.parse(responseDB.responseText);
        // Chỉ lấy id và name
        const list = fullList.map(combo => ({
            id: combo.id,
            name: combo.name
        }));
        SetCache(cacheKey, list);
        return list;
    }

    return [];
}

async function GetListCombo(forceRefresh = false) {
    const elementId = 'combo-id';
    const datalistId = 'list-combo';

    if (document.getElementById(elementId) == null) {
        return;
    }

    document.getElementById(elementId).disabled = true;

    const list = await FetchListCombo(forceRefresh);

    if (list && list.length > 0) {
        let ele = document.getElementById(datalistId);
        SetDataListOfIdName(ele, list);
    }

    document.getElementById(elementId).disabled = false;
}

async function FetchListCategory(forceRefresh = false) {
    const cacheKey = 'vbn_cache_categories';

    if (forceRefresh) {
        ClearCache(cacheKey);
    }

    if (!forceRefresh) {
        const cachedData = GetCache(cacheKey);
        if (cachedData) {
            if (DEBUG_ADMIN) console.log("📦 Loaded from cache: Categories");
            return cachedData;
        }
    }

    if (DEBUG_ADMIN) console.log("🌐 Loading from server: Categories");

    const searchParams = new URLSearchParams();
    let query = "/Category/GetListCategory";

    let responseDB = await RequestHttpPostPromise(searchParams, query);
    if (responseDB.responseText != "null") {
        const fullList = JSON.parse(responseDB.responseText);
        // Chỉ lấy id và name
        const list = fullList.map(category => ({
            id: category.id,
            name: category.name
        }));
        SetCache(cacheKey, list);
        return list;
    }

    return null;
}

async function GetListCategory(forceRefresh = false) {
    const elementId = 'category-id';
    const datalistId = 'list-category';

    if (document.getElementById(elementId) == null) {
        return;
    }

    document.getElementById(elementId).disabled = true;

    const list = await FetchListCategory(forceRefresh);

    if (list) {
        let ele = document.getElementById(datalistId);
        SetDataListOfIdName(ele, list);
    }

    document.getElementById(elementId).disabled = false;
}

async function FetchListAuthor(forceRefresh = false) {
    const cacheKey = 'vbn_cache_authors';

    if (forceRefresh) {
        ClearCache(cacheKey);
    }

    if (!forceRefresh) {
        const cachedData = GetCache(cacheKey);
        if (cachedData) {
            if (DEBUG_ADMIN) console.log("📦 Loaded from cache: Authors");
            return cachedData;
        }
    }

    if (DEBUG_ADMIN) console.log("🌐 Loading from server: Authors");

    const searchParams = new URLSearchParams();
    let query = "/Product/GetListAuthor";

    let responseDB = await RequestHttpPostPromise(searchParams, query);
    if (responseDB.responseText != "null") {
        const list = JSON.parse(responseDB.responseText);
        SetCache(cacheKey, list);
        return list;
    }

    return null;
}

async function GetListAuthor(forceRefresh = false) {
    const elementId = 'author-id';
    const datalistId = 'list-author';

    if (document.getElementById(elementId) == null) {
        return;
    }

    document.getElementById(elementId).disabled = true;

    const list = await FetchListAuthor(forceRefresh);

    if (list) {
        let ele = document.getElementById(datalistId);
        SetDataListOfString(ele, list);
    }

    document.getElementById(elementId).disabled = false;
}

async function FetchListTranslator(forceRefresh = false) {
    const cacheKey = 'vbn_cache_translators';

    if (forceRefresh) {
        ClearCache(cacheKey);
    }

    if (!forceRefresh) {
        const cachedData = GetCache(cacheKey);
        if (cachedData) {
            if (DEBUG_ADMIN) console.log("📦 Loaded from cache: Translators");
            return cachedData;
        }
    }

    if (DEBUG_ADMIN) console.log("🌐 Loading from server: Translators");

    const searchParams = new URLSearchParams();
    let query = "/Product/GetListTranslator";

    let responseDB = await RequestHttpPostPromise(searchParams, query);
    if (responseDB.responseText != "null") {
        const list = JSON.parse(responseDB.responseText);
        SetCache(cacheKey, list);
        return list;
    }

    return null;
}

async function GetListTranslator(forceRefresh = false) {
    const elementId = 'translator-id';
    const datalistId = 'list-translator';

    if (document.getElementById(elementId) == null) {
        return;
    }

    document.getElementById(elementId).disabled = true;

    const list = await FetchListTranslator(forceRefresh);

    if (list) {
        let ele = document.getElementById(datalistId);
        SetDataListOfString(ele, list);
    }

    document.getElementById(elementId).disabled = false;
}

async function FetchListPublisher(forceRefresh = false) {
    const cacheKey = 'vbn_cache_publishers';

    if (forceRefresh) {
        ClearCache(cacheKey);
    }

    if (!forceRefresh) {
        const cachedData = GetCache(cacheKey);
        if (cachedData) {
            if (DEBUG_ADMIN) console.log("📦 Loaded from cache: Publishers");
            return cachedData;
        }
    }

    if (DEBUG_ADMIN) console.log("🌐 Loading from server: Publishers");

    const searchParams = new URLSearchParams();
    let query = "/Publisher/GetListPublisher";

    let responseDB = await RequestHttpPostPromise(searchParams, query);
    if (responseDB.responseText != "null") {
        const fullList = JSON.parse(responseDB.responseText);
        // Chỉ lấy id và name
        const list = fullList.map(publisher => ({
            id: publisher.id,
            name: publisher.name
        }));
        SetCache(cacheKey, list);
        return list;
    }

    return [];
}

// Backward compatibility alias
async function GetListPubliserCore(forceRefresh = false) {
    return await FetchListPublisher(forceRefresh);
}

async function GetListPublisher(forceRefresh = false) {
    if (document.getElementById("publisher-id") == null) {
        return;
    }

    document.getElementById("publisher-id").disabled = true;

    const list = await FetchListPublisher(forceRefresh);

    if (list && list.length > 0) {
        let ele = document.getElementById("list-Publisher");
        SetDataListOfIdName(ele, list);
    }

    document.getElementById("publisher-id").disabled = false;
}

async function FetchListPublishingCompany(forceRefresh = false) {
    const cacheKey = 'vbn_cache_publishingcompanies';

    if (forceRefresh) {
        ClearCache(cacheKey);
    }

    if (!forceRefresh) {
        const cachedData = GetCache(cacheKey);
        if (cachedData) {
            if (DEBUG_ADMIN) console.log("📦 Loaded from cache: PublishingCompanies");
            return cachedData;
        }
    }

    if (DEBUG_ADMIN) console.log("🌐 Loading from server: PublishingCompanies");

    const searchParams = new URLSearchParams();
    let query = "/Product/GetListPublishingCompany";

    let responseDB = await RequestHttpPostPromise(searchParams, query);
    if (responseDB.responseText != "null") {
        const list = JSON.parse(responseDB.responseText);
        SetCache(cacheKey, list);
        return list;
    }

    return null;
}

async function GetListPublishingCompany(forceRefresh = false) {
    const elementId = 'publishing-company-id';
    const datalistId = 'list-publishing-company';

    if (document.getElementById(elementId) == null) {
        return;
    }

    document.getElementById(elementId).disabled = true;

    const list = await FetchListPublishingCompany(forceRefresh);

    if (list) {
        let ele = document.getElementById(datalistId);
        SetDataListOfString(ele, list);
    }

    document.getElementById(elementId).disabled = false;
}

async function GetTaxAndFeeCore(eEcommerceName) {
    const searchParams = new URLSearchParams();
    searchParams.append("eEcommerceName", eEcommerceName);
    let query = "/TikiDealDiscount/GetTaxAndFeeCore";

    let responseDB = await RequestHttpPostPromise(searchParams, query);

    let taxAndFee = null;
    if (responseDB.responseText != "null") {
        taxAndFee = JSON.parse(responseDB.responseText);
    }
    return taxAndFee;
}

function GetShopeeItemUrl(itemid) {
    return "https://shopee.vn/product/137637267/" + itemid;
}

function GetLazadaItemUrl(itemid) {
    return "https://www.lazada.vn/products/i" + itemid + ".html";
}

// https://tiki.vn/p76217978.html
// id: 76217978
function GetTikiItemUrl(itemid) {
    return "https://tiki.vn/p" + itemid + ".html";
}

function GetTMDTItemUrlFromCommonItem(commonItem) {
    let itemUrl = "";
    // Item là Tiki
    if (commonItem.eType == eTiki) {
        if (commonItem.tikiSuperId != 0) {// Có sản phẩm super Id
            itemUrl = GetTikiItemUrl(commonItem.tikiSuperId);
        }
        else {
            itemUrl = GetTikiItemUrl(commonItem.itemId);
        }
    }
    // Item là shopee
    else if (commonItem.eType == eShopee) {
        itemUrl = GetShopeeItemUrl(commonItem.itemId);
    }
    // Item là Lazada
    else if (commonItem.eType == eLazada) {
        itemUrl = GetLazadaItemUrl(commonItem.itemId);
    }
    //Item là Voi bé nhỏ
    else if (commonItem.eType == ePlayWithMe) {
        itemUrl = GenerateSanPhamUrlForCustomer(commonItem.name, commonItem.itemId);
    }
    return itemUrl;
}

function GetProductUrl(id) {
    return "/Product/UpdateDelete?id=" + id;
}

// Không tìm thấy đối tượng, hiển thông báo
function ShowDoesntFindId() {
    document.getElementById("result-find-id").remove();
    let ele = document.getElementById("doesnt-find-id");
    ele.style.display = "flex";
    // ele.style.alignItems = "center";
    // ele.style.justifyContent = "center";
}

function ShowCloseEye(ele) {
    ele.nextElementSibling.style.display = "block";
    ele.previousElementSibling.type = "password";

    ele.style.display = "none";
}

function ShowOpenEye(ele) {
    ele.previousElementSibling.style.display = "block";
    ele.previousElementSibling.previousElementSibling.type = "text";

    ele.style.display = "none";
}

async function CopyImageFromTMDTToWarehouseProduct(eType, imageUrl, productId) {
    const searchParams = new URLSearchParams();
    searchParams.append("eType", eType);
    searchParams.append("imageUrl", imageUrl);
    searchParams.append("productId", productId);


    let query = "/ProductECommerce/CopyImageFromTMDTToWarehouseProduct";

    ShowCircleLoader();
    let responseDB = await RequestHttpPostPromise(searchParams, query);
    RemoveCircleLoader();
    CheckStatusResponseAndShowPrompt(responseDB.responseText, "Chép ảnh thành công.", "Chép ảnh thất bại.");
}

async function UpdateStatusOfProduct(id, productStatus) {
    const searchParams = new URLSearchParams();
    searchParams.append("id", id);
    searchParams.append("statusOfProduct", productStatus);

    let url = "/Product/UpdateStatusOfProduct";
    let isOK = true;
    try {
        // Cập nhật vào db
        ShowCircleLoader();
        let responseDB = await RequestHttpGetPromise(searchParams, url);
        RemoveCircleLoader();
        CheckStatusResponseAndShowPrompt(responseDB.responseText, "Cập nhật thành công.", "Cập nhật thất bại.");
    }
    catch (error) {
        await CreateMustClickOkModal("Cập nhật trạng thái sản phẩm lỗi.", null);
        isOK = false;
    }

    return new Promise((resolve) => {
        resolve(isOK);
    });
}

// Trả về tên sàn
function GetECommerceType() {
    let ecommerce = eAll; // Tương ứng tất cả

    if (document.getElementById("tiki-e-ecommonerce-type").checked == true) {
        ecommerce = eTiki;
    }
    else if (document.getElementById("shopee-e-ecommonerce-type").checked == true) {
        ecommerce = eShopee;
    }
    else if (document.getElementById("lazada-e-ecommonerce-type").checked == true) {
        ecommerce = eLazada;
    }
    else if (document.getElementById("play-with-me-e-ecommonerce-type") != null &&
        document.getElementById("play-with-me-e-ecommonerce-type").checked == true) {
        ecommerce = ePlayWithMe;
    }
    else if (document.getElementById("tiktok-e-ecommonerce-type").checked == true) {
        ecommerce = eTikTok;
    }

    return ecommerce;
}

// Trả về chỉ số sàn kiểu int
function GetIntECommerceType() {
    let ecommerce = intAll; // Tương ứng tất cả

    if (document.getElementById("tiki-e-ecommonerce-type").checked == true) {
        ecommerce = intTiki;
    }
    else if (document.getElementById("shopee-e-ecommonerce-type").checked == true) {
        ecommerce = intShopee;
    }
    else if (document.getElementById("lazada-e-ecommonerce-type").checked == true) {
        ecommerce = intLazada;
    }
    else if (document.getElementById("play-with-me-e-ecommonerce-type").checked == true) {
        ecommerce = intPlayWithMe;
    }
    else if (document.getElementById("tiktok-e-ecommonerce-type").checked == true) {
        ecommerce = intTikTok;
    }
    else if (document.getElementById("manual-e-ecommonerce-type").checked == true) {
        ecommerce = intManual;
    }

    return ecommerce;
}

// --------- Xử lý tiền ----------------
// Add event khi nhập số tiền
function AddEventFormatInputVND(inputId) {
    const input = document.getElementById(inputId);

    // Format khi người dùng nhập
    input.addEventListener('input', function () {
        // Bỏ dấu phẩy cũ, lấy số "sạch"
        let rawValue = input.value.replace(/,/g, '');

        // Nếu là số, format lại
        if (!isNaN(rawValue) && rawValue !== '') {
            input.value = Number(rawValue).toLocaleString('en-US');
        }
    });
}

function SetFormattedMoneyInput(inputId, rawValue) {
    const input = document.getElementById(inputId);
    if (input) {
        const formatted = Number(rawValue || "").toLocaleString('en-US');
        input.value = formatted;
    }
}

// Khi cần lấy giá trị tiền để xử lý (submit, tính toán, v.v...)
function GetVNDValue(inputId) {
    const input = document.getElementById(inputId);
    let value = input.value.replace(/,/g, '');
    return parseInt(value, 10) || 0;
}

// Sắp xếp cột của bảng tăng hoặc giảm dần khi click vào <th>. Cột chứa giá trị số nguyên hoặc string nhưng
// lấy được số nguyên đầu tiên VD: 1234 con vịt => 1234
function SortTable(tableId, thEle) {
    const table = document.getElementById(tableId);
    const rows = Array.from(table.rows).slice(1); // Exclude the first row (header)

    // Determine if sorting is ascending or descending
    let isAscending = table.getAttribute("data-sort-order") !== "asc";
    table.setAttribute("data-sort-order", isAscending ? "asc" : "desc");
    let columnIndex = thEle.cellIndex;
    // Sort rows
    rows.sort((a, b) => {
        let valA = ExtractNumber(a.cells[columnIndex].innerText.trim());
        let valB = ExtractNumber(b.cells[columnIndex].innerText.trim());

        if (valA < valB) return isAscending ? -1 : 1;
        if (valA > valB) return isAscending ? 1 : -1;
        return 0;
    });

    // Reorder rows, keeping the header row unchanged
    rows.forEach(row => table.appendChild(row));
}

function ExtractNumber(text) {
    const match = text.match(/\d+/); // Extract the first number in the string
    return match ? parseInt(match[0], 10) : 0; // Convert to integer, default to 0 if no number found
}

// Từ loại sàn kiểu int trả về tên sàn
//public enum EECommerceType {
//    PLAYWITHME,
//    TIKI,
//    SHOPEE,
//    LAZADA,
//    ALL
//}
function GetEEcomnerceNameFromIntType(type) {
    let name = ePlayWithMe;
    if (type === intTiki) {
        name = eTiki;
    }
    else if (type === intShopee) {
        name = eShopee;
    }
    else if (type === intLazada) {
        name = eLazada;
    }
    else if (type === intTikTok) {
        name = eTikTok;
    }
    else if (type === intManual) {
        name = eManual;
    }
    return name;
}

// Hàm cập nhật cột STT, đánh số từ 1, trừ dòng tiêu đề
function updateSTT(tableId, sttIndex) {
    // Lấy bảng theo ID
    const table = document.getElementById(tableId);

    // Lấy tất cả các hàng (tr) của bảng
    const rows = table.getElementsByTagName("tr");

    // Duyệt qua các hàng, bắt đầu từ hàng thứ 2 (bỏ qua hàng tiêu đề)
    for (let i = 1; i < rows.length; i++) {
        const sttCell = rows[i].cells[sttIndex]; // chỉ số cột STT
        sttCell.textContent = i; // Gán số thứ tự
    }
}

// Từ file csv lấy được thông tin nhập kho
//code, quantity
//8938532871558, 10
//8938532871565, 10
//8938532871572, 10
function ConvertCSVForImport(csvId) {
    let data = [];
    const csvText = document.getElementById(csvId).value.trim();
    if (DEBUG) {
        console.log("csvText: " + csvText);
    }
    if (!csvText) {
        return data;
    }

    const rows = csvText.split('\n');
    const headers = rows[0].split(',');
    // hardcode header luôn vì có trường hợp gõ text header có ký tự Hoa
    headers[0] = "code";
    headers[1] = "quantity";

    data = rows.slice(1).map(row => {
        const values = row.split(',');
        return {
            [headers[0]]: values[0],
            [headers[1]]: values[1] ? parseInt(values[1], 10) : 0
        };
    });
    if (DEBUG) {
        console.log("return of convertToCSV: " + JSON.stringify(data));
    }
    return data;
}


// Hàm cập nhật STT, hiển thị ở title
// indexColumn: Cột cập nhật title nội dung STT
// isHeader: true nếu table có dòng đầu là header
function UpdateSTT(table, indexColumn, isHeader) {
    if (DEBUG) {
        console.log("UpdateSTT CALL");
    }
    // Lấy tất cả các hàng trong bảng
    const rows = table.querySelectorAll('tbody tr');

    // Xác định điểm bắt đầu (nếu có header thì bỏ qua dòng đầu)
    const startIndex = isHeader ? 1 : 0;

    // Duyệt qua các hàng để cập nhật STT
    rows.forEach((row, index) => {
        if (index >= startIndex) {
            const sttCell = row.cells[indexColumn]; // Lấy ô cần cập nhật STT
            const sttValue = index - startIndex + 1; // Tính số thứ tự

            // Cập nhật thuộc tính title và nội dung ô (nếu cần)
            sttCell.setAttribute('title', `STT: ${sttValue}`);
        }
    });
}

// Viết hoa chữ cái đầu của từ
function CapitalizeWords(input) {
    if (input === null) {
        return null;
    }

    return input
        .toLowerCase() // Chuyển toàn bộ chuỗi về chữ thường
        .trim()
        .split(' ')    // Tách chuỗi thành mảng các từ
        .map(word => {
            let i = 0;
            // Bỏ qua các ký tự không phải chữ cái (hỗ trợ Unicode)
            while (i < word.length && !/\p{L}/u.test(word[i])) {
                i++;
            }
            // Nếu tìm thấy ký tự chữ cái, viết hoa ký tự đó
            return word.slice(0, i) +
                (i < word.length ? word[i].toUpperCase() : '') +
                word.slice(i + 1);
        })
        .join(' '); // Gộp các từ lại thành chuỗi
}

// Loại bỏ khoảng trắng ở đầu và cuối, viết hoa chữ cái đầu
function TrimCapitalizeWords(input) {
    let inputTemp = input.trim();
    return inputTemp
        .toLowerCase() // Chuyển toàn bộ chuỗi về chữ thường
        .split(' ')    // Tách chuỗi thành mảng các từ
        .map(word => word.charAt(0).toUpperCase() + word.slice(1)) // Viết hoa chữ cái đầu và giữ phần còn lại
        .join(' ');    // Gộp các từ lại thành chuỗi
}

// Cập nhật màu tên sản phẩm dựa theo trạng thái kinh doanh, ngừng kinh doanh, tồn kho
function UpdateProductNameStyle(p, status, quantity) {
    if (status == 2)// ngừng kinh doanh
    {
        p.style.color = "aqua";
        p.title = "Sản phẩm ngừng kinh doanh";
    }
    else if (quantity == 0) {
        p.style.color = "red";
        p.title = "Sản phẩm hết hàng";
    }
    else {
        p.style.color = "initial";
    }
}

// Chuyển tiếng Việt thành không có dấu
function RemoveVietnameseDiacritics(str) {
    return str
        .normalize('NFD')                    // Tách chữ và dấu
        .replace(/[\u0300-\u036f]/g, '')     // Xóa dấu
        .replace(/đ/g, 'd')                  // thay đ
        .replace(/Đ/g, 'D');                 // thay Đ
}

// Tạo slug SEO-friendly từ tên sản phẩm (giữ nguyên tiếng Việt + chữ hoa/thường, chỉ thay space)
// VD: "Sách Doraemon Tập 1 - Bìa Mềm" -> "Sách-Doraemon-Tập-1-Bìa-Mềm"
// Giống Shopee: giữ nguyên dấu tiếng Việt, chữ hoa
/**
 * Generate SEO-friendly slug từ text (bỏ dấu tiếng Việt, lowercase, chỉ giữ chữ-số-dấu gạch ngang)
 * VD: "Bộ Sách Doraemon Tập 1" → "bo-sach-doraemon-tap-1"
 * Match với Common.GenerateSlug() trong C#
 */
function GenerateSlug(text) {
    if (!text || typeof text !== 'string' || text.trim() === '') {
        return '';
    }

    // Bỏ dấu tiếng Việt
    text = RemoveVietnameseDiacritics(text);

    // Lowercase
    text = text.toLowerCase().trim();

    // Thay khoảng trắng thành -
    text = text.replace(/\s+/g, '-');

    // Bỏ ký tự đặc biệt, chỉ giữ chữ cái, số, dấu gạch ngang
    text = text.replace(/[^a-z0-9\-]/g, '');

    // Bỏ dấu - thừa (nếu có nhiều dấu - liên tiếp)
    text = text.replace(/-+/g, '-');

    // Trim dấu - ở đầu/cuối
    text = text.replace(/^-+|-+$/g, '');

    return text;
}

function GenerateSlugId(name, id) {
    return GenerateSlug(name) + "-" + id;
}

function GetFormattedDate(date) {
    return date.toLocaleDateString(undefined, {
        year: 'numeric',
        month: '2-digit',
        day: '2-digit'
    });
}

// Helper: Lấy URL ảnh thumbnail sản phẩm kho (với fallback)
function GetKhoThumbnailUrl_JPGFormat(sanPhamKhoId) {
    // Path pattern: /Media/Product/{Id}_320/0.{ext}
    // Try: 0.jpg, 0.png, 0.webp
    const basePath = `/Media/Product/${sanPhamKhoId}_320/`;

    // Return first one (browser will try to load, show broken if not exists)
    // We could use onerror to fallback, but simpler to just use jpg as default
    return basePath + '0.jpg';
}

function GetKhoThumbnailUrl_PNGFormat(sanPhamKhoId) {
    // Path pattern: /Media/Product/{Id}_320/0.{ext}
    // Try: 0.jpg, 0.png, 0.webp
    const basePath = `/Media/Product/${sanPhamKhoId}_320/`;

// Return first one (browser will try to load, show broken if not exists)
// We could use onerror to fallback, but simpler to just use jpg as default
    return basePath + '0.png';
}

// Tính % giảm giá
function CalculateDiscountPercent(bookCoverPrice, salePrice) {
    if (bookCoverPrice <= 0) return 0;
    const discount = ((bookCoverPrice - salePrice) / bookCoverPrice) * 100;
    return Math.round(discount); // Làm tròn số nguyên
}

function GenerateSanPhamUrlForCustomer(name, id) {
    return "/San-Pham/" + GenerateSlugId(name, id);
}

// ========================================
// COPY UTILITIES - Tạo icon & copy với visual feedback
// ========================================

/**
 * Tạo SVG copy icon
 * @param {Object} options - Tùy chọn {
 *   size: '16' (default) | '18' | số khác,
 *   color: '#007bff' (default) | màu khác,
 *   title: 'Copy' (default) | text khác,
 *   className: '' (optional) | CSS class
 * }
 * @returns {string} HTML string của SVG icon
 */
function CreateCopyIcon(options = {}) {
    const size = options.size || '16';
    const color = options.color || 'white';
    const title = options.title || 'Copy';
    const className = options.className || 'copy-icon';

    return `<span class="${className}" style="cursor: pointer; color: ${color}; user-select: none; display: inline-flex; align-items: center; opacity: 0.9;" title="${title}">
        <svg xmlns="http://www.w3.org/2000/svg" width="${size}" height="${size}" viewBox="0 0 115.77 122.88" fill="currentColor">
            <path d="M89.62,13.96v7.73h12.19h0.01v0.02c3.85,0.01,7.34,1.57,9.86,4.1c2.5,2.51,4.06,5.98,4.07,9.82h0.02v0.02 v73.27v0.01h-0.02c-0.01,3.84-1.57,7.33-4.1,9.86c-2.51,2.5-5.98,4.06-9.82,4.07v0.02h-0.02h-61.7H40.1v-0.02 c-3.84-0.01-7.34-1.57-9.86-4.1c-2.5-2.51-4.06-5.98-4.07-9.82h-0.02v-0.02V92.51H13.96h-0.01v-0.02c-3.84-0.01-7.34-1.57-9.86-4.1 c-2.5-2.51-4.06-5.98-4.07-9.82H0v-0.02V13.96v-0.01h0.02c0.01-3.85,1.58-7.34,4.1-9.86c2.51-2.5,5.98-4.06,9.82-4.07V0h0.02h61.7 h0.01v0.02c3.85,0.01,7.34,1.57,9.86,4.1c2.5,2.51,4.06,5.98,4.07,9.82h0.02V13.96L89.62,13.96z M79.04,21.69v-7.73v-0.02h0.02 c0-0.91-0.39-1.75-1.01-2.37c-0.61-0.61-1.46-1-2.37-1v0.02h-0.01h-61.7h-0.02v-0.02c-0.91,0-1.75,0.39-2.37,1.01 c-0.61,0.61-1,1.46-1,2.37h0.02v0.01v64.59v0.02h-0.02c0,0.91,0.39,1.75,1.01,2.37c0.61,0.61,1.46,1,2.37,1v-0.02h0.01h12.19V35.65 v-0.01h0.02c0.01-3.85,1.58-7.34,4.1-9.86c2.51-2.5,5.98-4.06,9.82-4.07v-0.02h0.02H79.04L79.04,21.69z M105.18,108.92V35.65v-0.02 h0.02c0-0.91-0.39-1.75-1.01-2.37c-0.61-0.61-1.46-1-2.37-1v0.02h-0.01h-61.7h-0.02v-0.02c-0.91,0-1.75,0.39-2.37,1.01 c-0.61,0.61-1,1.46-1,2.37h0.02v0.01v73.27v0.02h-0.02c0,0.91,0.39,1.75,1.01,2.37c0.61,0.61,1.46,1,2.37,1v-0.02h0.01h61.7h0.02 v0.02c0.91,0,1.75-0.39,2.37-1.01c0.61-0.61,1-1.46,1-2.37h-0.02V108.92L105.18,108.92z"/>
        </svg>
    </span>`;
}

/**
 * Copy text vào clipboard với visual feedback (đổi màu icon/button)
 * @param {string} text - Text cần copy
 * @param {HTMLElement} element - Icon/button element để hiển thị feedback
 * @param {Object} options - Tùy chọn {
 *   type: 'icon' (default) | 'button',
 *   successColor: '#28a745' (default),
 *   successIcon: null (default, chỉ đổi màu) | '✅' (thay SVG thành emoji),
 *   successText: null (default, không thay đổi text) | 'Đã copy',
 *   duration: 1500 (ms),
 *   originalColor: null (auto detect) | màu gốc
 * }
 */
function CopyWithVisualFeedback(text, element, options = {}) {
    const type = options.type || 'icon';
    const successColor = options.successColor || '#28a745';
    const successIcon = options.successIcon || null;
    const successText = options.successText || null;
    const duration = options.duration || 1500;

    navigator.clipboard.writeText(text).then(function() {
        // Icon type: chỉ đổi màu (hoặc thay icon nếu có successIcon)
        if (type === 'icon') {
            const originalHTML = element.innerHTML;
            const originalColor = element.style.color;
            const originalOpacity = element.style.opacity;

            // Chỉ thay icon nếu có successIcon option
            if (successIcon) {
                element.innerHTML = successIcon;
            }
            element.style.color = successColor;
            element.style.opacity = '1';

            setTimeout(function() {
                element.innerHTML = originalHTML;
                element.style.color = originalColor;
                element.style.opacity = originalOpacity;
            }, duration);
        }
        // Button type: thay text
        else if (type === 'button') {
            const originalHTML = element.innerHTML;
            const originalBg = element.style.background || window.getComputedStyle(element).background;

            if (successText) {
                element.innerHTML = successText;
            }
            element.style.background = successColor;
            element.classList.add('copied');

            setTimeout(function() {
                element.innerHTML = originalHTML;
                element.style.background = originalBg;
                element.classList.remove('copied');
            }, duration);
        }
    }, function(err) {
        console.error('Copy failed:', err);
        alert('Không thể copy. Vui lòng copy thủ công.');
    });
}


// Tạo icon copy và gắn sự kiện
/**
 * Tạo copy icon bên cạnh element chứa text
 * @param {string} elementId - ID của element chứa text cần copy
 * @param {object} options - Tùy chọn: { size, color, title, successColor }
 *
 * Usage: <span id="myText">Hello World</span>
 *        InitIconCopyAction('myText')
 *        → <span id="myText">Hello World</span> [📋]
 */
function InitIconCopyAction(elementId, options = {}) {
    const element = document.getElementById(elementId);

    if (!element) {
        return;
    }

    // ✅ Check xem đã init chưa (tránh duplicate)
    if (element.dataset.copyIconAdded === 'true') {
        return;
    }

    // Tạo container cho copy icon
    const iconWrapper = document.createElement('span');
    iconWrapper.className = 'common-copy-icon-wrapper';
    iconWrapper.style.cssText = 'margin-left: 8px; cursor: pointer; display: inline-block; vertical-align: middle;';

    // Tạo copy icon
    iconWrapper.innerHTML = CreateCopyIcon({
        size: options.size || '16',
        color: options.color || 'White',
        title: options.title || 'Copy',
        className: 'common-copy-icon'
    });

    // ✅ Insert icon BÊN CẠNH element (sau element)
    element.parentNode.insertBefore(iconWrapper, element.nextSibling);

    // Click handler để copy text
    const copyIcon = iconWrapper.querySelector('.common-copy-icon');
    const handleCopy = function() {
        const text = element.textContent.trim();
        if (!text) {
            if (DEBUG) console.warn(`#${elementId} has no text to copy`);
            return;
        }
        CopyWithVisualFeedback(text, this, {
            type: 'icon',
            successColor: options.successColor || '#28a745'
        });
    };

    copyIcon.addEventListener('click', handleCopy);

    // ✅ Đánh dấu đã init
    element.dataset.copyIconAdded = 'true';
    element._copyIconWrapper = iconWrapper;
    element._copyHandler = handleCopy;
}

function AutoInitBottomPhoneCopyIcon() {
    let target = { id: 'bottom-phone-number', title: 'Copy số điện thoại' };
    const element = document.getElementById(target.id);
    if (element) {
        InitIconCopyAction(target.id, {
            title: target.title,
            size: '16',
            color: '#007bff'
        });
    }
}

function CheckSanPhamIsCombo(sortName) {
    return sortName &&
        (sortName.toLowerCase().includes('combo') ||
            sortName.toLowerCase().includes('bộ'));
}

AutoInitBottomPhoneCopyIcon();
