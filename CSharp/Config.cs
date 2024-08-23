namespace AppConfig
{
    public interface Config
    {
        public static readonly string DOMAIN = "https://mtf.onepay.vn";
        public static readonly string PC_URL_PREFIX = "/paycollect/api/v1";
        public static readonly string PO_URL_PREFIX = "/onepayout/api/v1";
        public static readonly string PC_MERCHANT_ID = "TESTVFPC";
        public static readonly string PC_MERCHANT_KEY = "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAB";
        public static readonly string PO_MERCHANT_ID = "TESTONEPAY";
        public static readonly string PO_MERCHANT_KEY = "E59E4404AF6D42E6308014911B140011";
        public static readonly string yyyyMMdd = "yyyyMMdd";
        public static readonly string yyyyMMddTHHmmssZ = "yyyyMMddTHHmmssZ";
        public static readonly string PC_REGION = "onepay";
        public static readonly string PC_SERVICE = "paycollect";
        public static readonly string PO_REGION = "onepay";
        public static readonly string PO_SERVICE = "onepayout";
        public static readonly string PO_TAG = "SyncDSP";
    }
}