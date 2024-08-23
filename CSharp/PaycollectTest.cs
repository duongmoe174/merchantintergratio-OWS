using OWS;
using UtilOWS;
using System;
using System.Text.Json.Nodes;
using System.Globalization;
using System.Text;
using System.Text.Json;
using Newtonsoft.Json;
using System.Text.Json.Serialization;
using Newtonsoft.Json.Linq;
using AppConfig;

namespace PaycollectUtil
{
    public class PaycollectTest
    {
        public static readonly string yyyyMMdd = Config.yyyyMMdd;
        public static readonly string yyyyMMddTHHmmssZ = Config.yyyyMMddTHHmmssZ;
        public static readonly string partner = Config.PC_MERCHANT_ID;
        public static readonly string partnerHashCode = Config.PC_MERCHANT_KEY;
        public static readonly string domain = Config.DOMAIN;
        public static readonly string urlPrefix = Config.PC_URL_PREFIX;
        public static readonly string region = Config.PC_REGION;
        public static readonly string service = Config.PC_SERVICE;


        public static void CallCreateUser()
        {
            Console.WriteLine("========= START CALL CREATE USER =========");
            string reference = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
            DateTime currentDate = DateTime.UtcNow;
            string isoTime = currentDate.ToString(yyyyMMddTHHmmssZ, CultureInfo.InvariantCulture);
            IDictionary<string, string> headersSign = new Dictionary<string, string>();
            headersSign.Add(Authorization.X_OP_DATE_HEADER, isoTime);
            headersSign.Add(Authorization.X_OP_EXPIRES_HEADER, "3600");

            JsonObject data = new JsonObject();
            data.Add("name", "Duongtt");
            data.Add("gender", "male");
            data.Add("address", "So 1 Viet Nam");
            data.Add("mobile_number", "0367573988");
            data.Add("email", "duongtt@onepay.vn");
            data.Add("id_card", "034097997463");
            data.Add("issue_date", "11/21/2015 12:00:00 AM");
            data.Add("issue_by", "CA Ha Noi");
            data.Add("bank_id", "BIDVVNVX");
            data.Add("description", "test 1");

            IDictionary<string, string> queryParameter = new Dictionary<string, string>();

            string strContent = data.ToString();
            byte[] payload = Encoding.UTF8.GetBytes(strContent);

            string uri = urlPrefix + "/partners/" + partner + "/users/" + reference;
            Authorization auth = new Authorization(partner, partnerHashCode, "onepay", "paycollect", "PUT",
        uri, queryParameter, headersSign, payload, currentDate, 3600);

            string url = domain + uri;

            IDictionary<string, string> headerRequest = new Dictionary<string, string>();
            headerRequest.Add(Authorization.X_OP_AUTHORIZATION_HEADER, auth.sign());
            headerRequest.Add(Authorization.X_OP_DATE_HEADER, isoTime);
            headerRequest.Add(Authorization.X_OP_EXPIRES_HEADER, "3600");
            headerRequest.Add("Content-Type", "application/json");
            headerRequest.Add("Content-Length", strContent.Length.ToString());

            _ = Util.HttpPutRequest(url, strContent, headerRequest);
        }

        public static void CallGetUser()
        {
            Console.WriteLine("========= START CALL GET USER =========");
            string reference = "KH553766";
            DateTime currentDate = DateTime.UtcNow;
            string isoTime = currentDate.ToString(yyyyMMddTHHmmssZ, CultureInfo.InvariantCulture);
            IDictionary<string, string> headersSign = new Dictionary<string, string>();
            headersSign.Add(Authorization.X_OP_DATE_HEADER, isoTime);
            headersSign.Add(Authorization.X_OP_EXPIRES_HEADER, "3600");

            IDictionary<string, string> queryParameter = new Dictionary<string, string>();
            string strContent = "";
            byte[] payload = Encoding.UTF8.GetBytes(strContent);

            string uri = urlPrefix + "/partners/" + partner + "/users/" + reference;
            Authorization auth = new Authorization(partner, partnerHashCode, "onepay", "paycollect", "GET",
        uri, queryParameter, headersSign, payload, currentDate, 3600);

            string url = domain + uri;

            IDictionary<string, string> headerRequest = new Dictionary<string, string>();
            headerRequest.Add(Authorization.X_OP_AUTHORIZATION_HEADER, auth.sign());
            headerRequest.Add(Authorization.X_OP_DATE_HEADER, isoTime);
            headerRequest.Add(Authorization.X_OP_EXPIRES_HEADER, "3600");

            _ = Util.HttpGetRequest(url, headerRequest);
        }

        public static void CallBatchs()
        {
            string reference = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();

            JsonObject userInfo = new JsonObject();
            userInfo.Add("name", "Duongtt");
            userInfo.Add("gender", "male");
            userInfo.Add("address", "So 1 Viet Nam");
            userInfo.Add("mobile_number", "0367573988");
            userInfo.Add("email", "duongtt@onepay.vn");
            userInfo.Add("id_card", "034097997463");
            userInfo.Add("issue_date", "11/21/2015 12:00:00 AM");
            userInfo.Add("issue_by", "CA Ha Noi");
            userInfo.Add("bank_id", "BIDVVNVX");
            userInfo.Add("description", "test 1");

            JsonObject invoiceInfo = new JsonObject();
            invoiceInfo.Add("amount", "1000");
            invoiceInfo.Add("description", "chuyen tien");

            JsonObject contentUser = new JsonObject();
            contentUser.Add("name", "user");
            contentUser.Add("do_on", "alaways");
            contentUser.Add("method", "PUT");
            contentUser.Add("href", "/partners/" + partner + "/users/" + reference);
            contentUser.Add("body", userInfo);

            JsonObject contentInvoice = new JsonObject();
            contentInvoice.Add("name", "invoice");
            contentInvoice.Add("do_on", "201");
            contentInvoice.Add("method", "PUT");
            contentInvoice.Add("href", "/partners/" + partner + "/users/" + reference + "/invoices/" + reference);
            contentInvoice.Add("body", invoiceInfo);

            JsonArray bodyRequest = new JsonArray();
            bodyRequest.Add(contentUser);
            bodyRequest.Add(contentInvoice);

            DateTime currentDate = DateTime.UtcNow;
            string isoTime = currentDate.ToString(yyyyMMddTHHmmssZ, CultureInfo.InvariantCulture);

            IDictionary<string, string> headersSign = new Dictionary<string, string>();
            headersSign.Add(Authorization.X_OP_DATE_HEADER, isoTime);
            headersSign.Add(Authorization.X_OP_EXPIRES_HEADER, "3600");

            IDictionary<string, string> queryParameter = new Dictionary<string, string>();

            string strContent = bodyRequest.ToString();
            byte[] payload = Encoding.UTF8.GetBytes(strContent);

            string uri = urlPrefix + "/batchs";

            Authorization authorization = new Authorization(partner, partnerHashCode, "onepay", "paycollect", "POST", uri, queryParameter, headersSign, payload, currentDate, 3600);

            string requestUrl = domain + uri;

            IDictionary<string, string> headerRequest = new Dictionary<string, string>();
            headerRequest.Add(Authorization.X_OP_AUTHORIZATION_HEADER, authorization.sign());
            headerRequest.Add(Authorization.X_OP_DATE_HEADER, isoTime);
            headerRequest.Add(Authorization.X_OP_EXPIRES_HEADER, "3600");
            headerRequest.Add("Content-Type", "application/json");
            headerRequest.Add("Content-Length", strContent.Length.ToString());

            _ = Util.HttpPostRequest(requestUrl, strContent, headerRequest);
        }

        public static void VerifyOWSIpn()
        {
            Console.WriteLine("========= START VERIFY OWS IPN =========");

            /*
            Authorization IPN Debug: {canonicalRequest=PUT
            https%3A//webhook.site/be30d370-f469-4db6-bfc2-14c50c72b7f4%3Fid%3DTCLFE85427631D6D620

            x-op-date:20231211T092506Z
            x-op-expires:60000

            x-op-date;x-op-expires
            b1a2b8485c3601640b87e15a9a8c1114a50a105c6f5103c3ce317f18712fdbbe, stringToSign=OWS1-HMAC-SHA256
            20231211T092506Z
            20231211/onepay/paycollect/ows1_request
            2a5a2157ed278822ee21cdedf94c0b8dcea7ab45164d866a323055aab6c02659, 
            dateKey=82be7b86b51f62e8b4d980384346f918402f4fb43d9ddefb38060f059f47a6c3, 
            dateRegionKey=97f7ebdd7fb4e59045644648c581fb89fdb1cc7d535e1d97bfb9447edd47fe4b, 
            dateRegionServiceKey=2ce0894ec3547ef501b1ab94e79ca787db5c398631a8109ec5b0cfd0f80b3219, 
            signingKey=afb055ad4325599de733fea1583604a68a87e9be27e92923420c6d405fcc4c28}

            */

            string requestHeader = "{\"X-OP-Date\":\"20240821T024559Z\",\"X-OP-Expires\":\"60000\",\"X-OP-Authorization\":\"OWS1-HMAC-SHA256 Credential=OP_PARACAPC/20240821/onepay/paycollect/ows1_request,SignedHeaders=x-op-date;x-op-expires,Signature=2aaec3673b83f2dd4863e1ddb6789a0435c1e35adc537f856fee559f09cfcf79\",\"Content-Length\":\"374\",\"Content-type\":\"application/json\",\"Accept\":\"application/json\"}";
            JsonDocument jsonReqHeader = JsonDocument.Parse(requestHeader);
            string requestAuthorization = jsonReqHeader.RootElement.GetProperty(Authorization.X_OP_AUTHORIZATION_HEADER).GetString();
            string requestOWSDate = jsonReqHeader.RootElement.GetProperty(Authorization.X_OP_DATE_HEADER).GetString();
            string requestOWSExpries = jsonReqHeader.RootElement.GetProperty(Authorization.X_OP_EXPIRES_HEADER).GetString();

            string requestContent = "{\"bank_txn_ref\":\"BILGykzslSMLbSWdH5c\",\"create_time\":\"2024-08-21 09:45:58\",\"state\":\"Successful\",\"amount\":\"1325000\",\"remark\":\"NHAN TU 2281072020614 TRACE 821649 ND 65102965564\",\"currency\":\"VND\",\"user\":{\"id\":\"USRCA5FDC80B01E604D\",\"reference\":\"op51302\",\"name\":\"NW\"},\"account\":{\"id\":\"ACCC83AAED04B1D7CC2\",\"account_number\":\"06634082459\",\"bank_name\":\"VPBANK\",\"swift_code\":\"VPBKVNVX\"},\"merchant_id\":\"OP_PARACAPC\"}";

            JObject jsonContent = JsonConvert.DeserializeObject<JObject>(requestContent);

            string json1 = JsonConvert.SerializeObject(jsonContent);

            Console.WriteLine(json1);
            Console.WriteLine("==================" + json1.Equals(requestContent) + "==================");

            string requestURL = "https://banve.dongthienduong.com/api/v1/receive-one-pay?id=TCL0229150E6059D596";

            IDictionary<string, string> queryParameter = new Dictionary<string, string>();
            IDictionary<string, string> headerSign = new Dictionary<string, string>();
            headerSign.Add(Authorization.X_OP_DATE_HEADER, requestOWSDate);
            headerSign.Add(Authorization.X_OP_EXPIRES_HEADER, requestOWSExpries);

            byte[] payload = Encoding.UTF8.GetBytes(json1);
            DateTime timeStamp = Util.ParseIsoStringToDateTime(requestOWSDate);
            Console.WriteLine("Parse timeStamp from IPN: " + timeStamp);

            Authorization calAuth = new Authorization(partner, partnerHashCode, "onepay", "paycollect", "PUT", requestURL, queryParameter, headerSign, payload, timeStamp, int.Parse(requestOWSExpries));

            string calOWS = calAuth.sign();

            Console.WriteLine(calOWS);
            Console.WriteLine(requestAuthorization);

            if (calOWS.Equals(requestAuthorization))
            {
                Console.WriteLine(" ================ VALID ================ ");
            }
            else
            {
                Console.WriteLine(" ================ INVALID ================ ");
            }
        }
    }
}