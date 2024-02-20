<?php
include_once 'Util.php';
include_once 'Authorization.php';

function poGetAccountInfo()
{
    $date = new DateTime();
    $isoTime = formatTimeToYYYYMMDDTHHMMSSZ($date);
    $microtime = microtime(true);

    // Convert microtime to milliseconds
    $requestId = "" . round($microtime * 1000);

    $headerSign = array(
        "Accept" => "application/json",
        "Content-Type" => "application/json",
        "X-OP-Date" => $isoTime,
        "X-OP-Expires" => 3600,
    );

    $queryParamsMap = array(
        "request_id" => $requestId,
        "swift_code" => "ICBVVNVX",
        "amount" => "10000",
        "account_id" => "666859312888",
        "account_number" => "103000614434",
    );

    ksort($queryParamsMap);

    $queryParameter = array();
    $queryAfter = "?";

    foreach ($queryParamsMap as $key => $value) {
        $queryParameter[$key] = urlencode($value);
        $queryAfter = $queryAfter . $key . "=" . urlencode($value) . "&";
    }

    $uri = URL_PREFIX_PO . "/customers";

    $content = "";

    $auth = new Authorization(PARTNER_PO, PARTNER_SECRET_KEY_PO, "onepay", "onepayout", "GET", $uri, $queryParameter, $headerSign, $content, $date, 3600);

    $authString = $auth->sign();

    $urlRequest = DOMAIN_PREFIX . $uri . $queryAfter;

    $headerRequest = array(
        'Accept: application/json',
        'Content-Type: application/json',
        'X-OP-Date: ' . $isoTime,
        'X-OP-Authorization: ' . $authString,
        'X-OP-Expires: 3600',
    );
    print '<br>';
    print_r($urlRequest);
    print '<br>';

    callGetRequest($urlRequest, $headerRequest);
}