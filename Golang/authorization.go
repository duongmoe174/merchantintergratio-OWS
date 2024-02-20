package main

import (
	"crypto/hmac"
	"crypto/sha256"
	"encoding/hex"
	"fmt"
	"sort"
	"strings"
	"time"
)

const (
	EMPTY_BODY_SHA256      = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855"
	UNSIGNED_PAYLOAD       = "UNSIGNED-PAYLOAD"
	X_OP_AUTHORIZATION_HDR = "X-OP-Authorization"
	X_OP_DATE_HDR          = "X-OP-Date"
	X_OP_EXPIRES_HDR       = "X-OP-Expires"
	SCHEME                 = "OWS1"
	ALGORITHM              = "OWS1-HMAC-SHA256"
	TERMINATOR             = "ows1_request"
	DOMAIN_PREFIX          = "https://dev.onepay.vn"
)

type Authorization struct {
	AccessKeyId     string
	SecretAccessKey string
	Region          string
	Service         string
	HttpMethod      string
	Uri             string
	QueryParameters map[string]string
	SignedHeaders   map[string]string
	Payload         []byte
	DateTime        time.Time
	Expires         int
}

type User struct {
	Name         string `json:"name"`
	Gender       string `json:"gender"`
	Address      string `json:"address"`
	MobileNumber string `json:"mobile_number"`
	Email        string `json:"email"`
	IdCard       string `json:"id_card"`
	IssueDate    string `json:"issue_date"`
	IssueBy      string `json:"issue_by"`
	BankId       string `json:"bank_id"`
	Description  string `json:"description"`
}

type Invoice struct {
	Amount      string `json:"amount"`
	Description string `json:"description"`
}

type UserBatch struct {
	Name   string `json:"name"`
	DoOn   string `json:"do_on"`
	Method string `json:"method"`
	Href   string `json:"href"`
	Body   User   `json:"body"`
}

type InvoiceBatch struct {
	Name   string  `json:"name"`
	DoOn   string  `json:"do_on"`
	Method string  `json:"method"`
	Href   string  `json:"href"`
	Body   Invoice `json:"body"`
}

type IpnRequestHeader struct {
	XOPDATE       string `json:"X-OP-Date"`
	XOPEXPRIES    string `json:"X-OP-Expires"`
	XOPAUTH       string `json:"X-OP-Authorization"`
	ContentLength string `json:"Content-Length"`
	ContentType   string `json:"Content-type"`
	Accept        string `json:"Accept"`
}

func NewAuthorization(accessKeyId, secretAccessKey, region, service, httpMethod, uri string, queryParameters map[string]string, signedHeaders map[string]string, payload []byte, dateTime time.Time, expires int) *Authorization {
	auth := &Authorization{
		QueryParameters: make(map[string]string),
		SignedHeaders:   make(map[string]string),
		AccessKeyId:     accessKeyId,
		SecretAccessKey: secretAccessKey,
		DateTime:        dateTime,
		Region:          region,
		Service:         service,
		HttpMethod:      httpMethod,
		Uri:             uri,
		Expires:         expires,
		Payload:         payload,
	}

	if queryParameters != nil {
		for key, value := range queryParameters {
			auth.QueryParameters[key] = value
		}
	}

	if signedHeaders != nil {
		for key, value := range signedHeaders {
			auth.SignedHeaders[key] = value
		}
	}

	auth.sign()

	return auth
}

func uriEncode(data string, encodeSlash bool) string {
	var sb string

	for _, ch := range []byte(data) {
		if (ch >= 65 && ch <= 90) || (ch >= 97 && ch <= 122) || (ch >= 48 && ch <= 57) ||
			ch == 95 || ch == 45 || ch == 126 || ch == 46 || (ch == 47 && !encodeSlash) {
			sb += string(ch)
		} else {
			sb += fmt.Sprintf("%%%02X", ch)
		}
	}

	return sb
}

func (a *Authorization) sign() string {
	keysQueries := make([]string, 0, len(a.QueryParameters))
	for k := range a.QueryParameters {
		keysQueries = append(keysQueries, k)
	}
	sort.Strings(keysQueries)

	keysSignedHeaders := make([]string, 0, len(a.SignedHeaders))
	for k := range a.SignedHeaders {
		keysSignedHeaders = append(keysSignedHeaders, k)
	}
	sort.Strings(keysSignedHeaders)

	canonicalUri := uriEncode(a.Uri, false)
	canonicalQueryString := ""
	for _, key := range keysQueries {
		value := a.QueryParameters[key]
		if len(canonicalQueryString) > 0 {
			canonicalQueryString += "&"
		}
		canonicalQueryString += uriEncode(key, true) + "=" + uriEncode(value, true)
	}
	canonicalHeaders := ""
	buf := ""
	for _, key := range keysSignedHeaders {
		value := a.SignedHeaders[key]
		keyLowerCase := strings.ToLower(key)
		valueTrim := strings.TrimSpace(value)
		canonicalHeaders += keyLowerCase + ":" + valueTrim + "\n"
		if len(buf) > 0 {
			buf += ";"
		}
		buf += keyLowerCase
	}
	signedHeaderNames := buf
	hashsedPayLoad := ""
	if a.Payload != nil {
		if len(a.Payload) > 0 {
			hashsedPayLoad += hexBinary(sha256Hash(a.Payload))
		} else {
			hashsedPayLoad += EMPTY_BODY_SHA256
		}
	} else {
		hashsedPayLoad += UNSIGNED_PAYLOAD
	}

	canonicalRequest := a.HttpMethod + "\n" + canonicalUri + "\n" + canonicalQueryString + "\n" + canonicalHeaders + "\n" + signedHeaderNames + "\n" + hashsedPayLoad

	fmt.Println("canonicalRequest: ", canonicalRequest)

	timeStamp := FormatTimeToYYYYMMDDTHHMMSSZ(a.DateTime)

	scope := FormatTimeToYYYYMMDD(a.DateTime) + "/" + a.Region + "/" + a.Service + "/" + TERMINATOR

	stringToSign := ALGORITHM + "\n" + timeStamp + "\n" + scope + "\n" + hexBinary(sha256Hash([]byte(canonicalRequest)))
	fmt.Println("stringToSign: ", stringToSign)

	dateKey := hmacSha256([]byte(SCHEME+a.SecretAccessKey), FormatTimeToYYYYMMDD(a.DateTime))
	fmt.Println("dataKey: ", hexBinary(dateKey))

	dateRegionKey := hmacSha256(dateKey, a.Region)
	fmt.Println("dataRegionKey: ", hexBinary(dateRegionKey))

	dateRegionServiceKey := hmacSha256(dateRegionKey, a.Service)
	fmt.Println("dataRegionServiceKey: ", hexBinary(dateRegionServiceKey))

	signingKey := hmacSha256(dateRegionServiceKey, TERMINATOR)
	fmt.Println("signingKey: ", hexBinary(signingKey))

	signature := hexBinary(hmacSha256(signingKey, stringToSign))

	fmt.Println("Signature: ", signature)

	credential := a.AccessKeyId + "/" + FormatTimeToYYYYMMDD(a.DateTime) + "/" + a.Region + "/" + a.Service + "/" + TERMINATOR

	toString := ALGORITHM + " Credential=" + credential + ",SignedHeaders=" + signedHeaderNames + ",Signature=" + signature

	return toString
}

func hmacSha256(key []byte, data string) []byte {
	hash := hmac.New(sha256.New, key)
	hash.Write([]byte(data))
	return hash.Sum(nil)
}

func sha256Hash(data []byte) []byte {
	hash := sha256.New()
	hash.Write(data)
	return hash.Sum(nil)
}

func hexBinary(data []byte) string {
	return hex.EncodeToString(data)
}
