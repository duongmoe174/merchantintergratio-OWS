
using Newtonsoft.Json;
using OfficeOpenXml;
using System.Globalization;
using System.Text.Json.Nodes;
using UnidecodeSharpFork;
using UtilOWS;
using OWS;
using System.Text;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Runtime.CompilerServices;

namespace CListVA
{
    public class CListVAPC
    {
        public static readonly string yyyyMMdd = "yyyyMMdd";
        public static readonly string yyyyMMddTHHmmssZ = "yyyyMMddTHHmmssZ";
        public static readonly string partnerHashCode = "PC7525892B2E41A8845E210BF0114BA1";
        public static readonly string partner = "TESTPC1";
        public static readonly string domainPrefix = "https://mtf.onepay.vn";
        public static readonly string urlPrefix = "/paycollect/api/v1";

        public static readonly string EXCEL_IMPORT_PATH = "E:\\MerchantImplementation\\OnePayOWS\\resource\\new1.xlsx";
        public static readonly string EXCEL_EXPORT_PATH = "E:\\MerchantImplementation\\OnePayOWS\\resource\\new2.xlsx";

        public static async void UpdateNameListVA()
        {
            // Đường dẫn đến tệp Excel cần đọc
            string excelFilePath = EXCEL_IMPORT_PATH;

            Dictionary<string, Dictionary<string, string>> result = new Dictionary<string, Dictionary<string, string>>();

            using (ExcelPackage package = new ExcelPackage(new FileInfo(excelFilePath)))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];

                int rowCount = worksheet.Dimension.Rows;

                // Bắt đầu từ hàng thứ 2
                for (int row = 2; row <= rowCount; row++)
                {
                    // Tạo một Dictionary<string, string> mới cho mỗi dòng
                    Dictionary<string, string> innerDict = new Dictionary<string, string>();

                    // Lấy giá trị từ các cột 2, 3, 4, 5
                    for (int col = 2; col <= 5; col++)
                    {
                        // Lấy tên cột từ hàng 1 của Excel (assumed là header) và loại bỏ dấu
                        string propertyName = worksheet.Cells[1, col].Value != null ? worksheet.Cells[1, col].Value.ToString().Unidecode().Replace(" ", "") : "";

                        // Lấy giá trị từ cell tương ứng và loại bỏ dấu
                        string value = worksheet.Cells[row, col].Value != null ? worksheet.Cells[row, col].Value.ToString().Unidecode() : "";

                        // Thêm thuộc tính vào Dictionary<string, string> nội bộ
                        innerDict[propertyName] = value;
                    }

                    // Thêm Dictionary<string, string> vào kết quả với key là "Row" + số hàng
                    result[(row - 1).ToString()] = innerDict;
                }
                // Chuyển kết quả thành JSON
                string jsonResult = JsonConvert.SerializeObject(result, Formatting.Indented);
                Console.WriteLine("data students: " + jsonResult);

                int insertRow = 2;
                foreach (KeyValuePair<string, Dictionary<string, string>> outerKvp in result)
                {
                    Dictionary<string, string> innerDict = outerKvp.Value;
                    string makh = innerDict["MaKH"];
                    string masv = innerDict["MaSV"];
                    string hovatendem = innerDict["Hovatendem"];
                    string ten = innerDict["Ten"];

                    (HttpResponseMessage response, string content) httpResponse = await UpdateNameUser(makh, masv, hovatendem, ten);

                    Console.WriteLine(httpResponse.response.StatusCode);
                    Console.WriteLine(httpResponse.content);

                    if (HttpStatusCode.OK.Equals(httpResponse.response.StatusCode) && httpResponse.content != null)
                    {
                        string resContent = httpResponse.content;
                        JObject resJContent = JObject.Parse(resContent);
                        if (resJContent.ContainsKey("name") && resJContent.ContainsKey("accounts"))
                        {
                            string tentaikhoan = resJContent["name"].ToString();
                            string sotaikhoan = resJContent["accounts"][0]["account_number"].ToString();
                            worksheet.Cells[insertRow, 14].Value = tentaikhoan;
                            worksheet.Cells[insertRow, 15].Value = sotaikhoan;
                        }
                        else
                        {
                            worksheet.Cells[insertRow, 14].Value = "Conflict reference";
                            worksheet.Cells[insertRow, 15].Value = "Conflict reference";
                        }
                    }
                    else
                    {
                        worksheet.Cells[insertRow, 14].Value = "Internal server error";
                        worksheet.Cells[insertRow, 15].Value = "Internal server error";
                    }
                    insertRow += 1;
                }
                package.SaveAs(new FileInfo(EXCEL_EXPORT_PATH));
            }
        }

        public static async void CreateListVA()
        {
            // Đường dẫn đến tệp Excel cần đọc
            string excelFilePath = EXCEL_IMPORT_PATH;

            Dictionary<string, Dictionary<string, string>> result = new Dictionary<string, Dictionary<string, string>>();

            using (ExcelPackage package = new ExcelPackage(new FileInfo(excelFilePath)))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];

                int rowCount = worksheet.Dimension.Rows;

                // Bắt đầu từ hàng thứ 2
                for (int row = 2; row <= rowCount; row++)
                {
                    // Tạo một Dictionary<string, string> mới cho mỗi dòng
                    Dictionary<string, string> innerDict = new Dictionary<string, string>();

                    // Lấy giá trị từ các cột 2, 3, 4, 5
                    for (int col = 2; col <= 5; col++)
                    {
                        // Lấy tên cột từ hàng 1 của Excel (assumed là header) và loại bỏ dấu
                        string propertyName = worksheet.Cells[1, col].Value != null ? worksheet.Cells[1, col].Value.ToString().Unidecode().Replace(" ", "") : "";

                        // Lấy giá trị từ cell tương ứng và loại bỏ dấu
                        string value = worksheet.Cells[row, col].Value != null ? worksheet.Cells[row, col].Value.ToString().Unidecode() : "";

                        // Thêm thuộc tính vào Dictionary<string, string> nội bộ
                        innerDict[propertyName] = value;
                    }

                    // Thêm Dictionary<string, string> vào kết quả với key là "Row" + số hàng
                    result[(row - 1).ToString()] = innerDict;
                }
                // Chuyển kết quả thành JSON
                string jsonResult = JsonConvert.SerializeObject(result, Formatting.Indented);
                Console.WriteLine(jsonResult);

                int insertRow = 2;
                foreach (KeyValuePair<string, Dictionary<string, string>> outerKvp in result)
                {
                    Dictionary<string, string> innerDict = outerKvp.Value;
                    string makh = innerDict["MaKH"];
                    string masv = innerDict["MaSV"];
                    string hovatendem = innerDict["Hovatendem"];
                    string ten = innerDict["Ten"];

                    (HttpResponseMessage response, string content) httpResponse = await CreateUser(makh, masv, hovatendem, ten);

                    Console.WriteLine(httpResponse.response.StatusCode);
                    Console.WriteLine(httpResponse.content);

                    if (HttpStatusCode.OK.Equals(httpResponse.response.StatusCode) && httpResponse.content != null)
                    {
                        string resContent = httpResponse.content;
                        JObject resJContent = JObject.Parse(resContent);
                        if (resJContent.ContainsKey("name") && resJContent.ContainsKey("accounts"))
                        {
                            string tentaikhoan = resJContent["name"].ToString();
                            string sotaikhoan = resJContent["accounts"]["account_number"].ToString();
                            worksheet.Cells[insertRow, 14].Value = tentaikhoan;
                            worksheet.Cells[insertRow, 15].Value = sotaikhoan;
                        }
                        else
                        {
                            worksheet.Cells[insertRow, 14].Value = "Conflict reference";
                            worksheet.Cells[insertRow, 15].Value = "Conflict reference";
                        }
                    }
                    else
                    {
                        worksheet.Cells[insertRow, 14].Value = "Internal server error";
                        worksheet.Cells[insertRow, 15].Value = "Internal server error";
                    }
                    insertRow += 1;
                }
                package.SaveAs(new FileInfo(EXCEL_EXPORT_PATH));
            }
        }
        public static async Task<(HttpResponseMessage, string)> CreateUser(string makh, string masv, string hovatendem, string ten)
        {
            Console.WriteLine("========= START CALL CREATE USER =========");
            DateTime currentDate = DateTime.UtcNow;
            string isoTime = currentDate.ToString(yyyyMMddTHHmmssZ, CultureInfo.InvariantCulture);
            IDictionary<string, string> headersSign = new Dictionary<string, string>();
            headersSign.Add(OWS.Authorization.X_OP_DATE_HEADER, isoTime);
            headersSign.Add(OWS.Authorization.X_OP_EXPIRES_HEADER, "3600");

            JsonObject data = new JsonObject();
            data.Add("name", hovatendem + ten);
            data.Add("bank_id", "BIDVVNVX");
            data.Add("description", masv);

            IDictionary<string, string> queryParameter = new Dictionary<string, string>();

            string strContent = data.ToString();
            byte[] payload = Encoding.UTF8.GetBytes(strContent);

            string uri = urlPrefix + "/partners/" + partner + "/users/" + makh;
            OWS.Authorization auth = new OWS.Authorization(partner, partnerHashCode, "onepay", "paycollect", "PUT",
        uri, queryParameter, headersSign, payload, currentDate, 3600);

            string url = domainPrefix + uri;

            IDictionary<string, string> headerRequest = new Dictionary<string, string>();
            headerRequest.Add(OWS.Authorization.X_OP_AUTHORIZATION_HEADER, auth.sign());
            headerRequest.Add(OWS.Authorization.X_OP_DATE_HEADER, isoTime);
            headerRequest.Add(OWS.Authorization.X_OP_EXPIRES_HEADER, "3600");
            headerRequest.Add("Content-Type", "application/json");
            headerRequest.Add("Content-Length", strContent.Length.ToString());

            (HttpResponseMessage response, string content) httpResponse = await HttpPutRequest(url, strContent, headerRequest);
            return (httpResponse.response, httpResponse.content);
        }

        public static async Task<(HttpResponseMessage, string)> HttpPutRequest(string url, string content, IDictionary<string, string> headerRequest)
        {
            Console.WriteLine("========== start call http put =========");
            Console.WriteLine(url);
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "PUT";
            request.ContentType = "application/json";

            foreach (var entry in headerRequest)
            {
                string key = entry.Key;
                string value = entry.Value;
                request.Headers.Add(key, value);
            }

            // Write the JSON data to the request stream
            using (StreamWriter writer = new StreamWriter(request.GetRequestStream()))
            {
                writer.Write(content);
                writer.Flush();
            }

            try
            {
                // Get the response
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    HttpResponseMessage httpResponseMessage = new HttpResponseMessage(response.StatusCode);
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        string result = reader.ReadToEnd();
                        //Console.WriteLine(result);
                        return (httpResponseMessage, result);
                    }
                }
            }
            catch (WebException ex)
            {
                // Handle exceptions
                if (ex.Response is HttpWebResponse errorResponse)
                {
                    Console.WriteLine($"Error: {errorResponse.StatusCode} - {errorResponse.StatusDescription}");
                    // Handle error response
                    HttpResponseMessage httpResponseMessage = new HttpResponseMessage(errorResponse.StatusCode);
                    return (httpResponseMessage, "");
                }
                else
                {
                    Console.WriteLine($"Exception: {ex.Message}");
                    throw;
                }
            }
        }

        public static async Task<(HttpResponseMessage, string)> UpdateNameUser(string makh, string masv, string hovatendem, string ten)
        {
            Console.WriteLine("========= START CALL UPDATE NAME USER =========");
            DateTime currentDate = DateTime.UtcNow;
            string isoTime = currentDate.ToString(yyyyMMddTHHmmssZ, CultureInfo.InvariantCulture);
            IDictionary<string, string> headersSign = new Dictionary<string, string>();
            headersSign.Add(OWS.Authorization.X_OP_DATE_HEADER, isoTime);
            headersSign.Add(OWS.Authorization.X_OP_EXPIRES_HEADER, "3600");

            JsonObject data = new JsonObject();
            data.Add("name", "AUM " + hovatendem + ten);

            IDictionary<string, string> queryParameter = new Dictionary<string, string>();

            string strContent = data.ToString();
            byte[] payload = Encoding.UTF8.GetBytes(strContent);

            string uri = urlPrefix + "/partners/" + partner + "/users/" + makh;
            OWS.Authorization auth = new OWS.Authorization(partner, partnerHashCode, "onepay", "paycollect", "PATCH",
        uri, queryParameter, headersSign, payload, currentDate, 3600);

            string url = domainPrefix + uri;

            IDictionary<string, string> headerRequest = new Dictionary<string, string>();
            headerRequest.Add(OWS.Authorization.X_OP_AUTHORIZATION_HEADER, auth.sign());
            headerRequest.Add(OWS.Authorization.X_OP_DATE_HEADER, isoTime);
            headerRequest.Add(OWS.Authorization.X_OP_EXPIRES_HEADER, "3600");
            headerRequest.Add("Content-Type", "application/json");
            headerRequest.Add("Content-Length", strContent.Length.ToString());

            (HttpResponseMessage response, string content) httpResponse = await HttpPatchRequest(url, strContent, headerRequest);
            return (httpResponse.response, httpResponse.content);
        }

        public static async Task<(HttpResponseMessage, string)> HttpPatchRequest(string url, string content, IDictionary<string, string> headerRequest)
        {
            Console.WriteLine("========== start call http put =========");
            Console.WriteLine(url);
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "PATCH";
            request.ContentType = "application/json";

            foreach (var entry in headerRequest)
            {
                string key = entry.Key;
                string value = entry.Value;
                request.Headers.Add(key, value);
            }

            // Write the JSON data to the request stream
            using (StreamWriter writer = new StreamWriter(request.GetRequestStream()))
            {
                writer.Write(content);
                writer.Flush();
            }

            try
            {
                // Get the response
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    HttpResponseMessage httpResponseMessage = new HttpResponseMessage(response.StatusCode);
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        string result = reader.ReadToEnd();
                        //Console.WriteLine(result);
                        return (httpResponseMessage, result);
                    }
                }
            }
            catch (WebException ex)
            {
                // Handle exceptions
                if (ex.Response is HttpWebResponse errorResponse)
                {
                    Console.WriteLine($"Error: {errorResponse.StatusCode} - {errorResponse.StatusDescription}");
                    // Handle error response
                    HttpResponseMessage httpResponseMessage = new HttpResponseMessage(errorResponse.StatusCode);
                    return (httpResponseMessage, "");
                }
                else
                {
                    Console.WriteLine($"Exception: {ex.Message}");
                    throw;
                }
            }
        }
    }
}