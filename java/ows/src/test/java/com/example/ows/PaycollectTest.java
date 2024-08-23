package com.example.ows;

import java.io.IOException;
import java.text.DateFormat;
import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.HashMap;
import java.util.Map;
import java.util.TimeZone;

import io.vertx.core.json.JsonArray;
import io.vertx.core.json.JsonObject;

public class PaycollectTest {

  public static final DateFormat yyyyMMdd = new SimpleDateFormat("yyyyMMdd");
  public static final DateFormat yyyyMMddTHHmmssZ = new SimpleDateFormat("yyyyMMdd'T'HHmmss'Z'");
  static {
    yyyyMMdd.setTimeZone(TimeZone.getTimeZone("UTC"));
    yyyyMMddTHHmmssZ.setTimeZone(TimeZone.getTimeZone("UTC"));
  }

  public static final String PARTNER = "OP_PARACAPC";
  public static final String PARTNER_KEY = "2A98C3F19389C3DBF0031AC6E35153E2";
  public static final String URL_PREFIX = "/paycollect/api/v1";
  public static final String DOMAIN_PREFIX = "https://onepay.vn";

  public static void main(String[] args) throws Exception {
    verifyOWSIpn();
  }

  public static void callCreateUser() throws ParseException {
    String reference = System.currentTimeMillis() + "";
    String dateStr = "11/11/2021";
    Date timeStamp = new Date();
    SimpleDateFormat dateFormat = new SimpleDateFormat("dd/MM/yyyy");

    // Date javaDate = dateFormat.parse(dateStr);
    // System.out.println(javaDate);

    // String reference = "1699240042277";

    System.out.println("reference: " + reference);
    System.out.println("timeStamp" + timeStamp);

    JsonObject headers = new JsonObject();
    headers.put(Authorization.X_OP_DATE_HDR, yyyyMMddTHHmmssZ.format(timeStamp));
    headers.put(Authorization.X_OP_EXPIRES_HDR, "3600");

    JsonObject mapContent = new JsonObject();
    mapContent.put("name", "Duongtt");
    mapContent.put("gender", "male");
    mapContent.put("address", "So 1 Viet Nam");
    mapContent.put("mobile_number", "0367573988");
    mapContent.put("email", "duongtt@onepay.vn");
    mapContent.put("id_card", "034097997463");
    mapContent.put("issue_date", "11/21/2015 12:00:00 AM");
    mapContent.put("issue_by", "CA Ha Noi");
    mapContent.put("bank_id", "BIDVVNVX");
    mapContent.put("description", "test 1");

    System.out.println(mapContent);

    Map<String, Object> queryParameter = new JsonObject().getMap();

    String content = mapContent.toString();

    String uri = URL_PREFIX + "/partners/" + PARTNER + "/users/" + reference;

    Authorization auth = new Authorization(PARTNER, PARTNER_KEY, "onepay", "paycollect", "PUT",
        uri, queryParameter, headers.getMap(), content.getBytes(), timeStamp, 3600);

    Map<String, Object> headersRequset = new HashMap<>();
    headersRequset.put(Authorization.X_OP_AUTHORIZATION_HDR, auth.sign());
    headersRequset.put(Authorization.X_OP_DATE_HDR, yyyyMMddTHHmmssZ.format(timeStamp));
    headersRequset.put(Authorization.X_OP_EXPIRES_HDR, "3600");
    headersRequset.put("Content-Length", content.length() + "");
    headersRequset.put("Content-Type", "application/json");

    String url = DOMAIN_PREFIX + uri;

    Util.executePut(url, headersRequset, content);

  }

  public static void callGetUserByReference() throws IOException {
    // String reference = System.currentTimeMillis() + "";
    String reference = "1703125428507";
    String dateStr = "11/11/2021";
    Date timeStamp = new Date();
    SimpleDateFormat dateFormat = new SimpleDateFormat("dd/MM/yyyy");

    // Date javaDate = dateFormat.parse(dateStr);
    // System.out.println(javaDate);

    // String reference = "1699240042277";

    System.out.println("reference: " + reference);
    System.out.println("timeStamp" + timeStamp);

    JsonObject headersSign = new JsonObject();
    headersSign.put(Authorization.X_OP_DATE_HDR, yyyyMMddTHHmmssZ.format(timeStamp));
    headersSign.put(Authorization.X_OP_EXPIRES_HDR, "3600");

    Map<String, Object> queryParameter = new JsonObject().getMap();

    String content = "";
    System.out.println("Content-Length: " + content.length());

    String uri = URL_PREFIX + "/partners/" + PARTNER + "/users/" + reference;

    Authorization auth = new Authorization(PARTNER, PARTNER_KEY, "onepay", "paycollect", "GET",
        uri, queryParameter, headersSign.getMap(), content.getBytes(), timeStamp, 3600);

    String url = DOMAIN_PREFIX + uri;

    Map<String, Object> headersRequset = new HashMap<>();

    headersRequset.put("Content-Type", "application/json");
    headersRequset.put("Content-Length", content.length() + "");
    headersRequset.put(Authorization.X_OP_AUTHORIZATION_HDR, auth.sign());
    headersRequset.put(Authorization.X_OP_DATE_HDR, yyyyMMddTHHmmssZ.format(timeStamp));
    headersRequset.put(Authorization.X_OP_EXPIRES_HDR, "3600");
    Util.executeGet(url, headersRequset);
  }

  public static void callBatchs() {
    String reference = System.currentTimeMillis() + "";
    Date timeStamp = new Date();
    Map<String, Object> headersSign = new HashMap<>();
    headersSign.put(Authorization.X_OP_DATE_HDR, yyyyMMddTHHmmssZ.format(timeStamp));
    headersSign.put(Authorization.X_OP_EXPIRES_HDR, "3600");

    JsonObject userInfo = new JsonObject();
    userInfo.put("name", "Duongtt");
    userInfo.put("gender", "male");
    userInfo.put("putress", "So 1 Viet Nam");
    userInfo.put("mobile_number", "0367573988");
    userInfo.put("email", "duongtt@onepay.vn");
    userInfo.put("id_card", "034097997463");
    userInfo.put("issue_date", "11/21/2015 12:00:00 AM");
    userInfo.put("issue_by", "CA Ha Noi");
    userInfo.put("bank_id", "BIDVVNVX");
    userInfo.put("description", "test 1");

    JsonObject invoiceInfo = new JsonObject();
    invoiceInfo.put("amount", "1000");
    invoiceInfo.put("description", "chuyen tien");

    JsonObject contentUser = new JsonObject();
    contentUser.put("name", "user");
    contentUser.put("do_on", "alaways");
    contentUser.put("method", "PUT");
    contentUser.put("href", "/partners/" + PARTNER + "/users/" + reference);
    contentUser.put("body", userInfo);

    JsonObject contentInvoice = new JsonObject();
    contentInvoice.put("name", "invoice");
    contentInvoice.put("do_on", "201");
    contentInvoice.put("method", "PUT");
    contentInvoice.put("href", "/partners/" + PARTNER + "/users/" + reference + "/invoices/" + reference);
    contentInvoice.put("body", invoiceInfo);

    JsonArray bodyRequest = new JsonArray();
    bodyRequest.add(contentUser);
    bodyRequest.add(contentInvoice);

    Map<String, Object> queryParameter = new HashMap<>();

    String content = bodyRequest.toString();

    String uri = URL_PREFIX + "/batchs";

    Authorization auth = new Authorization(PARTNER, PARTNER_KEY, "onepay", "paycollect", "POST", uri, queryParameter,
        headersSign, content.getBytes(), timeStamp, 3600);

    String urlRequest = DOMAIN_PREFIX + uri;

    Map<String, Object> headerRequest = new HashMap<>();

    headerRequest.put(Authorization.X_OP_AUTHORIZATION_HDR, auth.sign());
    headerRequest.put(Authorization.X_OP_DATE_HDR, yyyyMMddTHHmmssZ.format(timeStamp));
    headerRequest.put(Authorization.X_OP_EXPIRES_HDR, "3600");
    headerRequest.put("Content-Length", content.length() + "");
    headerRequest.put("Content-Type", "application/json");
    System.out.println(bodyRequest);
    Util.executePost(urlRequest, headerRequest, content);
  }

  public static void verifyOWSIpn() {
    System.out.println("========= START VERIFY OWS IPN =========");
    /*
     * Authorization IPN Debug: {canonicalRequest=PUT
     * https%3A//webhook.site/be30d370-f469-4db6-bfc2-14c50c72b7f4%3Fid%
     * 3DTCLFE85427631D6D620
     *
     * x-op-date:20231211T092506Z
     * x-op-expires:60000
     *
     * x-op-date;x-op-expires
     * b1a2b8485c3601640b87e15a9a8c1114a50a105c6f5103c3ce317f18712fdbbe,
     * stringToSign=OWS1-HMAC-SHA256
     * 20231211T092506Z
     * 20231211/onepay/paycollect/ows1_request
     * 2a5a2157ed278822ee21cdedf94c0b8dcea7ab45164d866a323055aab6c02659,
     * dateKey=82be7b86b51f62e8b4d980384346f918402f4fb43d9ddefb38060f059f47a6c3,
     * dateRegionKey=
     * 97f7ebdd7fb4e59045644648c581fb89fdb1cc7d535e1d97bfb9447edd47fe4b,
     * dateRegionServiceKey=
     * 2ce0894ec3547ef501b1ab94e79ca787db5c398631a8109ec5b0cfd0f80b3219,
     * signingKey=afb055ad4325599de733fea1583604a68a87e9be27e92923420c6d405fcc4c28}
     *
     */

    String requestHeader = "{\"X-OP-Date\":\"20240821T024559Z\",\"X-OP-Expires\":\"60000\",\"X-OP-Authorization\":\"OWS1-HMAC-SHA256 Credential=OP_PARACAPC/20240821/onepay/paycollect/ows1_request,SignedHeaders=x-op-date;x-op-expires,Signature=2aaec3673b83f2dd4863e1ddb6789a0435c1e35adc537f856fee559f09cfcf79\",\"Content-Length\":\"374\",\"Content-type\":\"application/json\",\"Accept\":\"application/json\"}";
    JsonObject jsonHeader = new JsonObject(requestHeader);
    String requestAuth = jsonHeader.getString(Authorization.X_OP_AUTHORIZATION_HDR);
    String requestOPDate = jsonHeader.getString(Authorization.X_OP_DATE_HDR);
    int requestExpries = Integer.parseInt(jsonHeader.getString(Authorization.X_OP_EXPIRES_HDR));

    String requestContent = "{\"bank_txn_ref\":\"BILGykzslSMLbSWdH5c\",\"create_time\":\"2024-08-21 09:45:58\",\"state\":\"Successful\",\"amount\":\"1325000\",\"remark\":\"NHAN TU 2281072020614 TRACE 821649 ND 65102965564 \",\"currency\":\"VND\",\"user\":{\"id\":\"USRCA5FDC80B01E604D\",\"reference\":\"op51302\",\"name\":\"NW\"},\"account\":{\"id\":\"ACCC83AAED04B1D7CC2\",\"account_number\":\"06634082459\",\"bank_name\":\"VPBANK\",\"swift_code\":\"VPBKVNVX\"},\"merchant_id\":\"OP_PARACAPC\"}";

    String requestURL = "https://banve.dongthienduong.com/api/v1/receive-one-pay?id=TCL0229150E6059D596";

    Map<String, Object> queryParameters = new HashMap<>();
    Map<String, Object> headerSign = new HashMap<>();
    headerSign.put(Authorization.X_OP_DATE_HDR, requestOPDate);
    headerSign.put(Authorization.X_OP_EXPIRES_HDR, requestExpries);

    Date timeStamp = Util.parseIsoStringToDate(requestOPDate);

    Authorization calAuth = new Authorization(PARTNER, PARTNER_KEY, "onepay", "paycollect", "PUT", requestURL,
        queryParameters, headerSign, requestContent.getBytes(), timeStamp, requestExpries);

    String calOWS = calAuth.sign();

    System.out.println(requestAuth);
    System.out.println(calOWS);

    if (requestAuth.equals(calOWS)) {
      System.out.println("========= VALID =========");
    } else {
      System.out.println("========= INVALID =========");
    }
  }
}
