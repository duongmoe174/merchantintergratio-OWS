<?php
function formatTimeToYYYYMMDD($time)
{
    $result = $time->format("Ymd");
    return $result;
}

function formatTimeToYYYYMMDDTHHMMSSZ($time)
{
    $result = $time->format("Ymd\THis\Z");
    return $result;
}

function callPostRequest($url, $content, $headers)
{
    $ch = curl_init($url);
    // Set cURL options
    curl_setopt($ch, CURLOPT_CUSTOMREQUEST, 'POST');
    curl_setopt($ch, CURLOPT_POSTFIELDS, $content);
    curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
    curl_setopt($ch, CURLOPT_HTTPHEADER, $headers);
    $response = curl_exec($ch);

    // Check for cURL errors
    if (curl_errno($ch)) {
        echo 'cURL error: ' . curl_error($ch);
    }

    // Close cURL session
    curl_close($ch);

    // Handle the response as needed
    print '<br>';
    print_r($response);
}

function callPutRequest($url, $content, $headers)
{
    $ch = curl_init($url);
    // Set cURL options
    curl_setopt($ch, CURLOPT_CUSTOMREQUEST, 'PUT');
    curl_setopt($ch, CURLOPT_POSTFIELDS, $content);
    curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
    curl_setopt($ch, CURLOPT_HTTPHEADER, $headers);
    $response = curl_exec($ch);

    // Check for cURL errors
    if (curl_errno($ch)) {
        echo 'cURL error: ' . curl_error($ch);
    }

    // Close cURL session
    curl_close($ch);

    // Handle the response as needed
    print '<br>';
    print_r($response);
}

function callGetRequest($url, $headers)
{
    $ch = curl_init($url);
    // Set cURL options
    curl_setopt($ch, CURLOPT_CUSTOMREQUEST, 'GET');
    curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
    curl_setopt($ch, CURLOPT_HTTPHEADER, $headers);
    $response = curl_exec($ch);

    // Check for cURL errors
    if (curl_errno($ch)) {
        echo 'cURL error: ' . curl_error($ch);
    }

    // Close cURL session
    curl_close($ch);

    // Handle the response as needed
    print '<br>';
    print_r($response);
}

function parseIsoStringToDateObject($dateString)
{
    $dateTime = DateTime::createFromFormat('Ymd\THis\Z', $dateString);

    if ($dateTime instanceof DateTime) {
        return $dateTime;
    } else {
        return false; // Invalid date format
    }
}