package main

import (
	"encoding/json"
	"fmt"
	"strconv"
	"time"
)

const (
	PARTNER_PC           = "DUONGTT"
	PARTNER_HASH_CODE_PC = "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA"
	URL_PREFIX_PC        = "/paycollect/api/v1"
)

func PCcallBatchs() {
	currentTimeMilisecond := time.Now().UnixNano()
	reference := fmt.Sprintf("%d", currentTimeMilisecond) + ""
	date := time.Now()
	isoTime := FormatTimeToYYYYMMDDTHHMMSSZ(date)

	userBody := User{
		Name:         "Duongtt",
		Gender:       "male",
		Address:      "So 1 Viet Nam",
		MobileNumber: "0367573988",
		Email:        "duongtt@onepay.vn",
		IdCard:       "034097997463",
		IssueDate:    "11/21/2015 12:00:00 AM",
		IssueBy:      "CA Ha Noi",
		BankId:       "BIDVVNVX",
		Description:  "test 1",
	}

	invoiceBody := Invoice{
		Amount:      "1000",
		Description: "chuyen tien",
	}

	userContent := UserBatch{
		Name:   "user",
		DoOn:   "alaways",
		Method: "PUT",
		Href:   "/partners/" + PARTNER_PC + "/users/" + reference,
		Body:   userBody,
	}

	invoiceContent := InvoiceBatch{
		Name:   "invoice",
		DoOn:   "alaways",
		Method: "PUT",
		Href:   "/partners/" + PARTNER_PC + "/users/" + reference + "/invoices/" + reference,
		Body:   invoiceBody,
	}

	bodyRequest := []interface{}{userContent, invoiceContent}

	jsonData, err := json.Marshal(bodyRequest)
	if err != nil {
		fmt.Println("Lỗi khi chuyển đổi thành JSON:", err)
		return
	}

	queryParameters := make(map[string]string)

	signedHeaders := map[string]string{
		X_OP_DATE_HDR:    isoTime,
		X_OP_EXPIRES_HDR: "3600",
	}

	uri := URL_PREFIX_PC + "/batchs"

	auth := NewAuthorization(PARTNER_PC, PARTNER_HASH_CODE_PC, "onepay", "paycollect", "POST", uri, queryParameters, signedHeaders, []byte(jsonData), date, 3600)

	authString := auth.sign()

	urlRequest := DOMAIN_PREFIX + uri

	contentLength := string(len(jsonData))

	headerRequest := map[string]string{
		"Content-Type":         "application/json",
		"Content-Length":       contentLength,
		X_OP_AUTHORIZATION_HDR: authString,
		X_OP_DATE_HDR:          isoTime,
		X_OP_EXPIRES_HDR:       "3600",
	}

	CallPostRequest(urlRequest, string(jsonData), headerRequest)

}

func PCcallCreateUser() {
	currentTimeMilisecond := time.Now().UnixNano()
	reference := fmt.Sprintf("%d", currentTimeMilisecond) + ""
	date := time.Now()
	isoTime := FormatTimeToYYYYMMDDTHHMMSSZ(date)
	newUser := User{
		Name:         "Duongtt",
		Gender:       "male",
		Address:      "So 1 Viet Nam",
		MobileNumber: "0367573988",
		Email:        "duongtt@onepay.vn",
		IdCard:       "034097997463",
		IssueDate:    "11/21/2015 12:00:00 AM",
		IssueBy:      "CA Ha Noi",
		BankId:       "BIDVVNVX",
		Description:  "test 1",
	}
	jsonData, err := json.Marshal(newUser)
	if err != nil {
		fmt.Println("Lỗi khi chuyển đổi thành JSON:", err)
		return
	}
	queryParameters := make(map[string]string)
	signedHeaders := map[string]string{
		X_OP_DATE_HDR:    isoTime,
		X_OP_EXPIRES_HDR: "3600",
	}
	uri := URL_PREFIX_PC + "/partners/" + PARTNER_PC + "/users/" + reference
	auth := NewAuthorization(PARTNER_PC, PARTNER_HASH_CODE_PC, "onepay", "paycollect", "PUT", uri, queryParameters, signedHeaders, []byte(jsonData), date, 3600)
	authString := auth.sign()
	url := DOMAIN_PREFIX + uri

	contentLength := string(len(jsonData))

	headerRequest := map[string]string{
		"Content-Type":         "application/json",
		"Content-Length":       contentLength,
		X_OP_AUTHORIZATION_HDR: authString,
		X_OP_DATE_HDR:          isoTime,
		X_OP_EXPIRES_HDR:       "3600",
	}

	CallPutRequest(url, string(jsonData), headerRequest)
}

func PCcallGetUser() {
	reference := "1703125428507"
	date := time.Now()
	isoTime := FormatTimeToYYYYMMDDTHHMMSSZ(date)
	content := ""
	queryParameters := make(map[string]string)
	signedHeaders := map[string]string{
		X_OP_DATE_HDR:    isoTime,
		X_OP_EXPIRES_HDR: "3600",
	}
	uri := URL_PREFIX_PC + "/partners/" + PARTNER_PC + "/users/" + reference
	auth := NewAuthorization(PARTNER_PC, PARTNER_HASH_CODE_PC, "onepay", "paycollect", "GET", uri, queryParameters, signedHeaders, []byte(content), date, 3600)
	authString := auth.sign()
	url := DOMAIN_PREFIX + uri

	headerRequest := map[string]string{
		X_OP_AUTHORIZATION_HDR: authString,
		X_OP_DATE_HDR:          isoTime,
		X_OP_EXPIRES_HDR:       "3600",
	}

	CallGetRequest(url, headerRequest)
}

func PCverifyOWSIpn() {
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

	requestHeader := "{\"X-OP-Date\":\"20231211T092506Z\",\"X-OP-Expires\":\"60000\",\"X-OP-Authorization\":\"OWS1-HMAC-SHA256 Credential=DUONGTT/20231211/onepay/paycollect/ows1_request,SignedHeaders=x-op-date;x-op-expires,Signature=9cc2656195cb72032d32dca9055a88bfc1515422f9799eec45b98217612b993c\",\"Content-Length\":\"374\",\"Content-type\":\"application/json\",\"Accept\":\"application/json\"}"

	requestContent := "{\"bank_txn_ref\":\"BILDR9HC6ZPk64RlJCi\",\"create_time\":\"2023-12-11 16:28:04\",\"state\":\"Successful\",\"amount\":\"1000\",\"remark\":\"chuyen tien\",\"currency\":\"VND\",\"user\":{\"id\":\"USRBAEBC4737BCCE99E\",\"reference\":\"1702286519289\",\"name\":\"Duongtt\"},\"account\":{\"id\":\"ACC4EB3B682706F80D7\",\"account_number\":\"0000000000109990\",\"bank_name\":\"BIDV\",\"swift_code\":\"BIDVVNVX\"},\"merchant_id\":\"DUONGTT\"}"

	requestURL := "https://webhook.site/be30d370-f469-4db6-bfc2-14c50c72b7f4?id=TCLFE85427631D6D620"

	var jsonRequestHeader IpnRequestHeader
	err := json.Unmarshal([]byte(requestHeader), &jsonRequestHeader)
	if err != nil {
		fmt.Println("Error:", err)
		return
	}

	requestOPAuth := jsonRequestHeader.XOPAUTH
	requestOPDate := jsonRequestHeader.XOPDATE
	requestOPExpires := jsonRequestHeader.XOPEXPRIES

	queryParameters := make(map[string]string)
	signedHeaders := map[string]string{
		X_OP_DATE_HDR:    requestOPDate,
		X_OP_EXPIRES_HDR: requestOPExpires,
	}

	timeStamp := ParseIsoStringToDateObject(requestOPDate)

	expiresHeader, err := strconv.Atoi(requestOPExpires)
	if err != nil {
		fmt.Println("Error:", err)
		return
	}

	calAuth := NewAuthorization(PARTNER_PC, PARTNER_HASH_CODE_PC, "onepay", "paycollect", "PUT", requestURL, queryParameters, signedHeaders, []byte(requestContent), timeStamp, expiresHeader)

	stringCalAuth := calAuth.sign()
	fmt.Println(requestOPAuth)
	fmt.Println(stringCalAuth)
	if requestOPAuth == stringCalAuth {
		fmt.Println("============== VALID ==============")
	} else {
		fmt.Println("============== INVALID ==============")
	}

}
