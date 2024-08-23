using System.Globalization;
using System.Net;
using System.Text;
using OWS;
using UtilOWS;
using AppConfig;
using System.Text.Json.Nodes;

namespace PayOutUtil
{
    class PayOutTest
    {
        public static readonly string TAG = Config.PO_TAG;
        public static readonly string REGION = Config.PO_REGION;
        public static readonly string SERVICE = Config.PO_SERVICE;
        public static readonly string DOMAIN = Config.DOMAIN;
        public static readonly string URL_PREFIX = Config.PO_URL_PREFIX;
        public static readonly string PARTNER = Config.PO_MERCHANT_ID;
        public static readonly string PARTNER_KEY = Config.PO_MERCHANT_KEY;
        public static readonly string yyyyMMdd = Config.yyyyMMdd;
        public static readonly string yyyyMMddTHHmmssZ = Config.yyyyMMddTHHmmssZ;
        public static void GetAccountInfo()
        {
            // <base_url/customers/?swift_code=<swift_code>&account_number=<account_number>&card_number=<card_number>&request_id=<request_id>&amount=<amount>&account_id=<account_id>&currency_code=<amount>
            DateTime currentDate = DateTime.UtcNow;
            string isoTime = currentDate.ToString(yyyyMMddTHHmmssZ, CultureInfo.InvariantCulture);
            string requestId = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
            IDictionary<string, string> signedHeaders = new Dictionary<string, string>();
            signedHeaders.Add("Accept", "application/json");
            signedHeaders.Add("Content-Type", "application/json");
            signedHeaders.Add(OWS.Authorization.X_OP_DATE_HEADER, isoTime);
            signedHeaders.Add(OWS.Authorization.X_OP_EXPIRES_HEADER, "3600");

            //add parameters
            Dictionary<string, string> queryParamsMap = new Dictionary<string, string>();
            //queryParamsMap.Add("card_number", "");
            queryParamsMap.Add("request_id", requestId);
            queryParamsMap.Add("swift_code", "ICBVVNVX");
            queryParamsMap.Add("amount", "10000");
            queryParamsMap.Add("account_id", "666318942888");
            queryParamsMap.Add("account_number", "0899000019");
            //queryParamsMap.Add("currency_code", "VND");

            Dictionary<string, string> sortedQueryParamsMap = Util.SortParamsMap(queryParamsMap);

            IDictionary<string, string> queryParameters = new Dictionary<string, string>();
            StringBuilder queryAftrer = new StringBuilder("?");
            foreach (var items in sortedQueryParamsMap)
            {
                string key = items.Key;
                string value = items.Value;
                queryParameters.Add(key, WebUtility.UrlEncode(value));
                queryAftrer.Append(key).Append("=").Append(WebUtility.UrlEncode(value)).Append("&");
            }

            string uri = URL_PREFIX + "/customers";
            string content = "";
            byte[] payload = Encoding.UTF8.GetBytes(content);
            OWS.Authorization authorization = new OWS.Authorization(PARTNER, PARTNER_KEY, REGION, SERVICE, "GET", uri, queryParameters, signedHeaders, payload, currentDate, 3600);
            string authorizationString = authorization.sign();
            IDictionary<string, string> headerRequest = new Dictionary<string, string>();
            headerRequest.Add(OWS.Authorization.X_OP_DATE_HEADER, isoTime);
            headerRequest.Add(OWS.Authorization.X_OP_EXPIRES_HEADER, "3600");
            headerRequest.Add(OWS.Authorization.X_OP_AUTHORIZATION_HEADER, authorizationString);
            headerRequest.Add("Accept", "application/json");
            headerRequest.Add("Content-Type", "application/json");

            string urlReqeust = DOMAIN + uri + queryAftrer.ToString();
            _ = Util.HttpGetRequest(urlReqeust, headerRequest);
        }

        public static void FundsTransfer()
        {
            DateTime currentDate = DateTime.UtcNow;
            string isoTime = currentDate.ToString(yyyyMMddTHHmmssZ, CultureInfo.InvariantCulture);
            string fundTransferId = "FT" + DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
            string account_id = "666318942888";

            JsonObject bodyRequest = new JsonObject();
            bodyRequest.Add("account_number", "101201202321");
            bodyRequest.Add("amount", "20000");
            bodyRequest.Add("currency", "VND");
            bodyRequest.Add("funds_transfer_info", fundTransferId);
            bodyRequest.Add("holder_name", "TRAN THAI DUONG");
            bodyRequest.Add("remark", "TRAN THAI DUONG chuyen tien");
            bodyRequest.Add("swift_code", "ICBVVNVX");

            IDictionary<string, string> signedHeaders = new Dictionary<string, string>();
            //signedHeaders.Add("Accept", "application/json");
            //signedHeaders.Add("Content-Type", "application/json");
            signedHeaders.Add(OWS.Authorization.X_OP_DATE_HEADER, isoTime);
            signedHeaders.Add(OWS.Authorization.X_OP_EXPIRES_HEADER, "3600");

            IDictionary<string, string> queryParameters = new Dictionary<string, string>();

            string uri = URL_PREFIX + "/accounts/" + account_id + "/funds_transfers/" + fundTransferId;

            string strContent = bodyRequest.ToString();
            byte[] payload = Encoding.UTF8.GetBytes(strContent);

            OWS.Authorization authorization = new OWS.Authorization(PARTNER, PARTNER_KEY, REGION, SERVICE, "PUT", uri, queryParameters, signedHeaders, payload, currentDate, 3600);

            string requestUrl = DOMAIN + uri;

            IDictionary<string, string> headerRequest = new Dictionary<string, string>();
            headerRequest.Add(OWS.Authorization.X_OP_AUTHORIZATION_HEADER, authorization.sign());
            headerRequest.Add(OWS.Authorization.X_OP_DATE_HEADER, isoTime);
            headerRequest.Add(OWS.Authorization.X_OP_EXPIRES_HEADER, "3600");
            headerRequest.Add("Content-Type", "application/json");
            headerRequest.Add("Content-Length", strContent.Length.ToString());

            _ = Util.HttpPutRequest(requestUrl, strContent, headerRequest);
        }
    }
}