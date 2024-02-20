package com.example.ows;

import java.net.URLEncoder;
import java.text.DateFormat;
import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.HashMap;
import java.util.Map;
import java.util.TimeZone;
import java.util.TreeMap;

public class OnePayOut {
  public static void main(String[] args) {
    getAccountInfo();
  }

  public static final DateFormat yyyyMMdd = new SimpleDateFormat("yyyyMMdd");
  public static final DateFormat yyyyMMddTHHmmssZ = new SimpleDateFormat("yyyyMMdd'T'HHmmss'Z'");
  static {
    yyyyMMdd.setTimeZone(TimeZone.getTimeZone("UTC"));
    yyyyMMddTHHmmssZ.setTimeZone(TimeZone.getTimeZone("UTC"));
  }

  public static final String PARTNER = "TESTPAYOUT";
  public static final String PARTNER_KEY = "4E3BD3520CDCDC71D733227129B9D512";
  public static final String URL_PREFIX = "/onepayout/api/v1";
  public static final String DOMAIN_PREFIX = "https://dev.onepay.vn";

  public static void getAccountInfo() {
    try {
      Date currentDate = new Date();
      String isoTime = Util.format(yyyyMMddTHHmmssZ, currentDate);
      String requestId = System.currentTimeMillis() + "";
      Map<String, Object> signedHeader = new TreeMap<>();
      signedHeader.put("Accept", "application/json");
      signedHeader.put("Content-Type", "application/json");
      signedHeader.put(Authorization.X_OP_DATE_HDR, isoTime);
      signedHeader.put(Authorization.X_OP_EXPIRES_HDR, "3600");

      // add parameters
      Map<String, Object> queryParamsMap = new TreeMap<>();
      queryParamsMap.put("request_id", requestId);
      queryParamsMap.put("swift_code", "ICBVVNVX");
      queryParamsMap.put("amount", "10000");
      queryParamsMap.put("account_id", "666859312888");
      queryParamsMap.put("account_number", "103000614434");

      Map<String, Object> queryParameters = new TreeMap<>();
      StringBuilder queryAfter = new StringBuilder("?");

      for (Map.Entry<String, Object> items : queryParamsMap.entrySet()) {
        String key = items.getKey();
        String value = items.getValue().toString();
        queryParameters.put(key, URLEncoder.encode(value, "UTF-8"));
        queryAfter.append(key).append("=").append(URLEncoder.encode(value, "UTF-8")).append("&");
      }

      String uri = URL_PREFIX + "/customers";
      String content = "";
      byte[] payload = content.getBytes();

      Authorization auth = new Authorization(PARTNER, PARTNER_KEY, "onepay", "onepayout", "GET", uri,
          queryParameters,
          signedHeader, payload, currentDate, 3600);
      String authString = auth.sign();

      String requestUrl = DOMAIN_PREFIX + uri + queryAfter;

      Map<String, Object> headerRequest = new HashMap<>();
      headerRequest.put(Authorization.X_OP_AUTHORIZATION_HDR, authString);
      headerRequest.put(Authorization.X_OP_DATE_HDR, isoTime);
      headerRequest.put(Authorization.X_OP_EXPIRES_HDR, "3600");
      headerRequest.put("Accept", "application/json");
      headerRequest.put("Content-Type", "application/json");

      Util.executeGet(requestUrl, headerRequest);
    } catch (Exception e) {
      System.out.println(e.getMessage());
    }
  }
}
