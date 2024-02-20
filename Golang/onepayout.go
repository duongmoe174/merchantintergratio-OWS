package main

import (
	"fmt"
	"net/url"
	"time"
)

const (
	PARTNER_PAYOUT           = "TESTPAYOUT"
	PARTNER_HASH_CODE_PAYOUT = "4E3BD3520CDCDC71D733227129B9D512"
	URL_PREFIX_PAYOUT        = "/onepayout/api/v1"
)

func POgetAccountInfo() {
	currentTimeMilisecond := time.Now().UnixNano()
	requestId := fmt.Sprintf("%d", currentTimeMilisecond) + ""
	date := time.Now()
	isoTime := FormatTimeToYYYYMMDDTHHMMSSZ(date)

	singedHeaders := map[string]string{
		"Accept":         "application/json",
		"Content-Type":   "application/json",
		X_OP_DATE_HDR:    isoTime,
		X_OP_EXPIRES_HDR: "3600",
	}

	queryParamsMap := map[string]string{
		"request_id":     requestId,
		"swift_code":     "ICBVVNVX",
		"amount":         "10000",
		"account_id":     "666859312888",
		"account_number": "103000614434",
	}

	sortedQueryParamsMap := sortParams(queryParamsMap)

	queryParamters := make(map[string]string)

	queryAfter := "?"

	for _, items := range sortedQueryParamsMap {
		queryParamters[items.Key] = url.QueryEscape(items.Value)
		queryAfter = queryAfter + items.Key + "=" + url.QueryEscape(items.Value) + "&"
	}

	uri := URL_PREFIX_PAYOUT + "/customers"
	content := ""
	payload := []byte(content)
	auth := NewAuthorization(PARTNER_PAYOUT, PARTNER_HASH_CODE_PAYOUT, "onepay", "onepayout", "GET", uri, queryParamters, singedHeaders, payload, date, 3600)
	authString := auth.sign()

	requestURL := DOMAIN_PREFIX + uri + queryAfter

	headerRequest := map[string]string{
		X_OP_AUTHORIZATION_HDR: authString,
		X_OP_DATE_HDR:          isoTime,
		X_OP_EXPIRES_HDR:       "3600",
		"Accept":               "application/json",
		"Content-Type":         "application/json",
	}

	CallGetRequest(requestURL, headerRequest)
}
