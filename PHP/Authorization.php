<?php



define("EMPTY_BODY_SHA256", "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855");
define("UNSIGNED_PAYLOAD", "UNSIGNED-PAYLOAD");
define("X_OP_AUTHORIZATION_HEADER", "X-OP-Authorization");
define("X_OP_DATE_HEADER", "X-OP-Date");
define("X_OP_EXPIRES_HEADER", "X-OP-Expires");
define("SCHEME", "OWS1");
define("ALGORITHM", 'OWS1-HMAC-SHA256');
define("TERMINATOR", "ows1_request");
define("PARTNER_PC", "DUONGTT");
define("PARTNER_SECRET_KEY_PC", "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA");
define("PARTNER_PO", "TESTPAYOUT");
define("PARTNER_SECRET_KEY_PO", "4E3BD3520CDCDC71D733227129B9D512");
define("DOMAIN_PREFIX", "https://dev.onepay.vn");
define("URL_PREFIX_PC", "/paycollect/api/v1");
define("URL_PREFIX_PO", "/onepayout/api/v1");

class Authorization
{
    public $httpMethod;
    public $uri;
    public $queryParameters;
    public $region;
    public $service;
    public $signedHeaders;
    public $accessKeyId;
    public $secretAccessKey;
    public $expires;
    public $timeStamp;
    public $payload;

    public function __construct($iAccessKeyId, $iSecretAccessKey, $iRegion, $iService, $iHttpMethod, $iUri, $iQueryParameters, $iSignedHeaders, $iPayload, $iTimeStamp, $iExpires)
    {
        $this->accessKeyId = $iAccessKeyId;
        $this->secretAccessKey = $iSecretAccessKey;
        $this->region = $iRegion;
        $this->service = $iService;
        $this->httpMethod = $iHttpMethod;
        $this->uri = $iUri;
        $this->queryParameters = $iQueryParameters;
        $this->signedHeaders = $iSignedHeaders;
        $this->payload = $iPayload;
        $this->timeStamp = $iTimeStamp;
        $this->expires = $iExpires;
    }

    public function sign()
    {
        $canonicalUri = uriEncode($this->uri, false);
        $canonicalQueryString = "";
        foreach ($this->queryParameters as $key => $value) {
            if (strlen($canonicalQueryString) > 0) {
                $canonicalQueryString .= "&";
            }
            $canonicalQueryString .= uriEncode($key, true) . "=" . uriEncode(strval($value), true);
        }

        $canonicalHeaders = "";
        $buf = "";
        foreach ($this->signedHeaders as $key => $value) {
            $canonicalHeaders .= strtolower($key) . ":" . trim(strval($value)) . "\n";
            if (strlen($buf) > 0) {
                $buf .= ";";
            }
            $buf .= strtolower($key);
        }

        $signedHeaderNames = $buf;
        $hashedPayload = "";
        $hashedPayload .= sha256Hash($this->payload);
        $canonicalRequest = $this->httpMethod . "\n" . $canonicalUri . "\n" . $canonicalQueryString . "\n" . $canonicalHeaders . "\n" . $signedHeaderNames . "\n" . $hashedPayload;


        $timeStamp = formatTimeToYYYYMMDDTHHMMSSZ($this->timeStamp);
        $scope = formatTimeToYYYYMMDD($this->timeStamp) . "/" . $this->region . "/" . $this->service . "/" . TERMINATOR;
        $stringToSign = ALGORITHM . "\n" . $timeStamp . "\n" . $scope . "\n" . sha256Hash($canonicalRequest);
        $dateKey = hmacSha256(SCHEME . $this->secretAccessKey, formatTimeToYYYYMMDD($this->timeStamp));
        $dateRegionKey = hmacSha256Hex($dateKey, $this->region);
        $dateRegionServiceKey = hmacSha256Hex($dateRegionKey, $this->service);
        $signingKey = hmacSha256Hex($dateRegionServiceKey, TERMINATOR);
        $credential = $this->accessKeyId . "/" . $scope;
        $signature = hmacSha256Hex($signingKey, $stringToSign);
        print '<br>';
        print_r($canonicalRequest);
        print '<br>';
        print_r(" stringToSign: " . $stringToSign);
        print '<br>';
        print_r(" dateKey: " . $dateKey);
        print '<br>';
        print_r(" dateRegionKey: " . $dateRegionKey);
        print '<br>';
        print_r(" dateRegionServiceKey: " . $dateRegionServiceKey);
        print '<br>';
        print_r(" signingKey: " . $signingKey);
        print '<br>';
        print_r(" signature: " . $signature);
        print '<br>';
        $ows = ALGORITHM . " Credential=" . $credential . ",SignedHeaders=" . $signedHeaderNames . ",Signature=" . $signature;
        return $ows;
    }
}
function uriEncode($data, $encodeSlash)
{
    $result = "";
    $dataBytes = unpack("C*", $data); // Unpack the UTF-8 string into an array of byte values

    foreach ($dataBytes as $ch) {
        if (
            ($ch >= 65 && $ch <= 90) ||
            ($ch >= 97 && $ch <= 122) ||
            ($ch >= 48 && $ch <= 57) ||
            $ch === 95 ||
            $ch === 45 ||
            $ch === 126 ||
            $ch === 46 ||
            ($ch === 47 && !$encodeSlash)
        ) {
            $result .= chr($ch);
        } else {
            $result .= "%" . strtoupper(dechex($ch));
        }
    }

    return $result;
}
function sha256Hash($data)
{
    return hash('sha256', $data);
}

function hmacSha256($key, $data)
{
    return hash_hmac('sha256', $data, $key);
}
function hmacSha256Hex($key, $data)
{
    return hash_hmac('sha256', $data, pack('H*', $key));
}
