using System.Globalization;
using System.Net;
using System.Text;
using OWS;
using UtilOWS;

namespace PayOutUtil
{
    class PayOutTest
    {
        public static readonly string TAG = "SyncDSP";
        public static readonly string REGION = "onepay";
        public static readonly string SERVICE = "onepayout";
        public static readonly string DOMAIN = "https://dev.onepay.vn";
        public static readonly string URL_PREFIX = "/onepayout/api/v1";
        public static readonly string PARTNER = "TESTPAYOUT";
        public static readonly string PARTNER_KEY = "4E3BD3520CDCDC71D733227129B9D512";
        public static readonly string yyyyMMdd = "yyyyMMdd";
        public static readonly string yyyyMMddTHHmmssZ = "yyyyMMddTHHmmssZ";
        public static void getAccountInfo()
        {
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
            queryParamsMap.Add("request_id", requestId);
            queryParamsMap.Add("swift_code", "ICBVVNVX");
            queryParamsMap.Add("amount", "10000");
            queryParamsMap.Add("account_id", "666859312888");
            queryParamsMap.Add("account_number", "103000614434");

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


    }
}