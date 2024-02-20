<?php
include_once 'Util.php';
include_once 'Authorization.php';

function pcCallCreateUser()
{
    $date = new DateTime();
    $isoTime = formatTimeToYYYYMMDDTHHMMSSZ($date);
    $microtime = microtime(true);

    // Convert microtime to milliseconds
    $reference = "TEST" . round($microtime * 1000);
    $headersSign = array(
        X_OP_DATE_HEADER => $isoTime,
        X_OP_EXPIRES_HEADER => "3600"
    );

    $dataJson = array(
        "name" => "Duongtt",
        "gender" => "male",
        "address" => "So 1 Viet Nam",
        "mobile_number" => "0367573988",
        "email" => "duongtt@onepay.vn",
        "id_card" => "034097997463",
        "issue_date" => "11/21/2015 12:00:00 AM",
        "issue_by" => "CA Ha Noi",
        "bank_id" => "BIDVVNVX",
        "description" => "test 1",
    );
    $data = json_encode($dataJson, JSON_UNESCAPED_SLASHES);

    $queryParameter = array();

    $uri = URL_PREFIX_PC . "/partners/" . PARTNER_PC . "/users/" . $reference;

    $auth = new Authorization(PARTNER_PC, PARTNER_SECRET_KEY_PC, "onepay", "paycollect", "PUT", $uri, $queryParameter, $headersSign, $data, $date, 3600);
    $stringAuth = $auth->sign();
    $url = DOMAIN_PREFIX . $uri;
    print '<br>';
    print_r($url);
    $contentLength = strlen($data);
    $headerRequset = array(
        'Content-Type: application/json',
        'X-OP-Date: ' . $isoTime,
        'X-OP-Authorization: ' . $stringAuth,
        'X-OP-Expires: 3600',
        'Content-Length: ' . $contentLength
    );

    callPutRequest($url, $data, $headerRequset);
}

function pcCallGetUser()
{
    $date = new DateTime();
    $isoTime = formatTimeToYYYYMMDDTHHMMSSZ($date);
    $reference = "TEST1702348699518";
    $headersSign = array(
        X_OP_DATE_HEADER => $isoTime,
        X_OP_EXPIRES_HEADER => "3600"
    );
    $data = "";
    $queryParameter = array();
    $uri = URL_PREFIX_PC . "/partners/" . PARTNER_PC . "/users/" . $reference;
    $auth = new Authorization(PARTNER_PC, PARTNER_SECRET_KEY_PC, "onepay", "paycollect", "GET", $uri, $queryParameter, $headersSign, $data, $date, 3600);
    $stringAuth = $auth->sign();
    $url = DOMAIN_PREFIX . $uri;
    print '<br>';
    print_r($url);

    $headersRequest = array(
        'Content-Type: application/json',
        'X-OP-Date: ' . $isoTime,
        'X-OP-Authorization: ' . $stringAuth,
        'X-OP-Expires: 3600',
    );

    callGetRequest($url, $headersRequest);
}

function pcCallBatchs()
{
    $date = new DateTime();
    $isoTime = formatTimeToYYYYMMDDTHHMMSSZ($date);
    $microtime = microtime(true);

    // Convert microtime to milliseconds
    $reference = "TEST" . round($microtime * 1000);

    $headersSign = array(
        X_OP_DATE_HEADER => $isoTime,
        X_OP_EXPIRES_HEADER => "3600"
    );

    $userBody = array(
        "name" => "Duongtt",
        "gender" => "male",
        "address" => "So 1 Viet Nam",
        "mobile_number" => "0367573988",
        "email" => "duongtt@onepay.vn",
        "id_card" => "034097997463",
        "issue_date" => "11/21/2015 12:00:00 AM",
        "issue_by" => "CA Ha Noi",
        "bank_id" => "BIDVVNVX",
        "description" => "test 1",
    );


    $invoiceBody = array(
        "amount" => "1000",
        "description" => "chuyen tien"
    );

    $contentUser = array(
        "name" => "user",
        "do_on" => "alaways",
        "method" => "PUT",
        "href" => "/partners/" . PARTNER_PC . "/users/" . $reference,
        "body" => $userBody,
    );

    $contentInvoice = array(
        "name" => "invoice",
        "do_on" => "201",
        "method" => "PUT",
        "href" => "/partners/" . PARTNER_PC . "/users/" . $reference . "/invoices/" . $reference,
        "body" => $invoiceBody,
    );

    $bodyRequest = array($contentUser, $contentInvoice);

    $jsonData = json_encode($bodyRequest, JSON_UNESCAPED_UNICODE);

    $uri = URL_PREFIX_PC . "/batchs";

    $queryParameter = array();

    $auth = new Authorization(PARTNER_PC, PARTNER_SECRET_KEY_PC, "onepay", "paycollect", "POST", $uri, $queryParameter, $headersSign, $jsonData, $date, 3600);
    $stringAuth = $auth->sign();

    $requestURL = DOMAIN_PREFIX . $uri;

    $contentLength = strlen($jsonData);
    $headerRequset = array(
        'Content-Type: application/json',
        'X-OP-Date: ' . $isoTime,
        'X-OP-Authorization: ' . $stringAuth,
        'X-OP-Expires: 3600',
        'Content-Length: ' . $contentLength
    );

    echo $jsonData;

    callPostRequest($requestURL, $jsonData, $headerRequset);

}

function pcVerifyOWSIpn()
{
    /*
            Authorization IPN Debug: {canonicalRequest=PUT
            https%3A//webhook.site/be30d370-f469-4db6-bfc2-14c50c72b7f4%3Fid%3DTCLFE85427631D6D620

            x-op-date:20231211T092506Z
            x-op-expires:60000

            x-op-date;x-op-expires
            b1a2b8485c3601640b87e15a9a8c1114a50a105c6f5103c3ce317f18712fdbbe, stringToSign=OWS1-HMAC-SHA256
            20231211T092506Z
            20231211/onepay/paycollect/ows1_request
            2a5a2157ed278822ee21cdedf94c0b8dcea7ab45164d866a323055aab6c02659
            dateKey=82be7b86b51f62e8b4d980384346f918402f4fb43d9ddefb38060f059f47a6c3
            dateRegionKey=97f7ebdd7fb4e59045644648c581fb89fdb1cc7d535e1d97bfb9447edd47fe4b
            dateRegionServiceKey=2ce0894ec3547ef501b1ab94e79ca787db5c398631a8109ec5b0cfd0f80b3219
            signingKey=afb055ad4325599de733fea1583604a68a87e9be27e92923420c6d405fcc4c28}

    */

    $requestHeader = '{"X-OP-Date":"20231211T092506Z","X-OP-Expires":"60000","X-OP-Authorization":"OWS1-HMAC-SHA256 Credential=DUONGTT/20231211/onepay/paycollect/ows1_request,SignedHeaders=x-op-date;x-op-expires,Signature=9cc2656195cb72032d32dca9055a88bfc1515422f9799eec45b98217612b993c","Content-Length":"374","Content-type":"application/json","Accept":"application/json"}';

    $requestContent = '{"bank_txn_ref":"BILDR9HC6ZPk64RlJCi","create_time":"2023-12-11 16:28:04","state":"Successful","amount":"1000","remark":"chuyen tien","currency":"VND","user":{"id":"USRBAEBC4737BCCE99E","reference":"1702286519289","name":"Duongtt"},"account":{"id":"ACC4EB3B682706F80D7","account_number":"0000000000109990","bank_name":"BIDV","swift_code":"BIDVVNVX"},"merchant_id":"DUONGTT"}';

    $requestUrl = 'https://webhook.site/be30d370-f469-4db6-bfc2-14c50c72b7f4?id=TCLFE85427631D6D620';

    $jsonRequestHeader = json_decode($requestHeader);

    $requestXOPAuth = "";
    $requestXOPDate = "";
    $requestXOPExp = "";

    if (isset($jsonRequestHeader->{'X-OP-Authorization'})) {
        $requestXOPAuth = $jsonRequestHeader->{'X-OP-Authorization'};
    }

    if (isset($jsonRequestHeader->{'X-OP-Date'})) {
        $requestXOPDate = $jsonRequestHeader->{'X-OP-Date'};
    }

    if (isset($jsonRequestHeader->{'X-OP-Expires'})) {
        $requestXOPExp = $jsonRequestHeader->{'X-OP-Expires'};
    }

    $headersSign = array(
        X_OP_DATE_HEADER => strval($requestXOPDate),
        X_OP_EXPIRES_HEADER => strval($requestXOPExp),
    );

    $queryParameter = array();

    $timeStamp = parseIsoStringToDateObject($requestXOPDate);

    $calOWS = new Authorization("DUONGTT", "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA", "onepay", "paycollect", "PUT", $requestUrl, $queryParameter, $headersSign, $requestContent, $timeStamp, intval($requestXOPExp));

    $calAuth = $calOWS->sign();

    $compare = strcmp($calAuth, $requestXOPAuth);

    print '<br>';
    echo $requestXOPAuth;
    print '<br>';
    echo $calAuth;
    print '<br>';

    if ($compare == 0) {
        echo "The strings are equal.";
    } elseif ($compare < 0) {
        echo "String 1 is less than String 2.";
    } else {
        echo "String 1 is greater than String 2.";
    }


}
