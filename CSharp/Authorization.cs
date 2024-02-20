using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace OWS
{
    public class Authorization
    {
        public static readonly string EMPTY_BODY_SHA256 = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855";
        public static readonly string UNSIGNED_PAYLOAD = "UNSIGNED-PAYLOAD";
        public static readonly string X_OP_AUTHORIZATION_HEADER = "X-OP-Authorization";
        public static readonly string X_OP_DATE_HEADER = "X-OP-Date";
        public static readonly string X_OP_EXPIRES_HEADER = "X-OP-Expires";
        public static readonly string SCHEME = "OWS1";
        public static readonly string ALGORITHM = "OWS1-HMAC-SHA256";
        public static readonly string TERMINATOR = "ows1_request";
        public static readonly string yyyyMMdd = "yyyyMMdd";
        public static readonly string yyyyMMddTHHmmssZ = "yyyyMMddTHHmmssZ";

        private string accessKeyId;
        private string secretAccessKey;
        private string region;
        private string service;
        private string httpMethod;
        private string uri;
        private IDictionary<string, string> queryParameters;
        private IDictionary<string, string> signedHeader;
        private byte[] payload;
        private DateTime timeStamp;
        private int expires;

        public Authorization(string accessKeyId, string secretAccessKey, string region, string service, string httpMethod, string uri, IDictionary<string, string> queryParameters, IDictionary<string, string> signedHeader, byte[] payload, DateTime timeStamp, int expires)
        {
            this.accessKeyId = accessKeyId;
            this.secretAccessKey = secretAccessKey;
            this.region = region;
            this.service = service;
            this.httpMethod = httpMethod;
            this.uri = uri;
            this.queryParameters = queryParameters;
            this.signedHeader = signedHeader;
            this.payload = payload;
            this.timeStamp = timeStamp;
            this.expires = expires;
        }

        public string sign()
        {
            try
            {
                string canonicalUri = uriEncode(uri, false);

                StringBuilder canonicalQueryString = new StringBuilder();
                foreach (KeyValuePair<string, string> entry in queryParameters)
                {
                    string key = entry.Key;
                    string value = entry.Value;
                    if (canonicalQueryString.Length > 0)
                    {
                        canonicalQueryString.Append("&");
                    }
                    canonicalQueryString.Append(uriEncode(key, true)).Append("=").Append(uriEncode(value, true));
                }

                StringBuilder canonicalHeaders = new StringBuilder();

                StringBuilder buf = new StringBuilder();

                foreach (KeyValuePair<string, string> entry in signedHeader)
                {
                    string key = entry.Key;
                    string value = entry.Value;
                    canonicalHeaders.Append(key.ToLower()).Append(":").Append(value.Trim()).Append("\n");
                    if (buf.Length > 0)
                    {
                        buf.Append(";");
                    }
                    buf.Append(key.ToLower());
                }

                string signedHeaderNames = buf.ToString();

                string hashedPayload = (payload != null) ? (payload.Length > 0 ? hex(sha256Hash(payload)) : EMPTY_BODY_SHA256) : UNSIGNED_PAYLOAD;

                string canonicalRequest = httpMethod + "\n" + canonicalUri + "\n" + canonicalQueryString.ToString() + "\n" + canonicalHeaders.ToString() + "\n" + signedHeaderNames + "\n" + hashedPayload;

                string timeStampIso = timeStamp.ToUniversalTime().ToString(yyyyMMddTHHmmssZ, CultureInfo.InvariantCulture);

                string scope = timeStamp.ToString(yyyyMMdd, CultureInfo.InvariantCulture) + "/" + region + "/" + service + "/" + TERMINATOR;

                string stringToSign = ALGORITHM + "\n" + timeStampIso + "\n" + scope + "\n" + hex(sha256Hash(canonicalRequest));

                byte[] dateKey = hmacSha256(SCHEME + secretAccessKey, timeStamp.ToString(yyyyMMdd, CultureInfo.InvariantCulture));
                byte[] dateRegionKey = hmacSha256(dateKey, region);
                byte[] dateRegionServiceKey = hmacSha256(dateRegionKey, service);
                byte[] signingKey = hmacSha256(dateRegionServiceKey, TERMINATOR);
                string signature = hex(hmacSha256(signingKey, stringToSign));

                string credential = accessKeyId + "/" + scope;

                string ows = ALGORITHM + " Credential=" + credential + ",SignedHeaders=" + signedHeaderNames + ",Signature=" + signature;

                IDictionary<string, string> owsDebug = new Dictionary<string, string>();

                owsDebug.Add("CanonicalRequest", canonicalRequest);
                owsDebug.Add("StringToSign", stringToSign);
                owsDebug.Add("Datekey", hex(dateKey));
                owsDebug.Add("DateRegionKey", hex(dateRegionKey));
                owsDebug.Add("DateRegionServiceKey", hex(dateRegionServiceKey));
                owsDebug.Add("SigningKey", hex(signingKey));
                owsDebug.Add("Signature", signature);

                foreach (var entry in owsDebug)
                {
                    string key = entry.Key;
                    string value = entry.Value;
                    Console.WriteLine(key + ": " + value);
                }

                return ows;
            }

            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return "";
        }

        private static string uriEncode(string data, bool encodeSlash)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char ch in Encoding.UTF8.GetBytes(data))
            {
                if ((ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z')
                    || (ch >= '0' && ch <= '9')
                    || ch == '_' || ch == '-' || ch == '~' || ch == '.'
                    || (ch == '/' && !encodeSlash)) sb.Append(ch);
                else sb.Append("%").Append(string.Format("{0:X2}", (int)ch));
            }
            return sb.ToString();
        }

        private static byte[] hmacSha256(string key, string data) { return hmacSha256(Encoding.UTF8.GetBytes(key), data); }
        private static byte[] hmacSha256(byte[] key, string data)
        {
            var kha = KeyedHashAlgorithm.Create("HMACSHA256");
            kha.Key = key;
            return kha.ComputeHash(Encoding.UTF8.GetBytes(data));
        }

        private static byte[] sha256Hash(string data) { return sha256Hash(Encoding.UTF8.GetBytes(data)); }

        private static HashAlgorithm SHA256Algorithm = HashAlgorithm.Create("SHA-256");
        private static byte[] sha256Hash(byte[] data) { return SHA256Algorithm.ComputeHash(data); }

        private static string hex(byte[] data)
        {
            StringBuilder sb = new StringBuilder();
            foreach (byte b in data) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}