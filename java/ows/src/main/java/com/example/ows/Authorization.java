package com.example.ows;

import java.security.MessageDigest;
import java.text.DateFormat;
import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.Map;
import java.util.TimeZone;
import java.util.logging.Logger;

import javax.crypto.Mac;
import javax.crypto.spec.SecretKeySpec;

public class Authorization {

  public static final Logger logger = Logger.getLogger(Authorization.class.getName());
  public static final String EMPTY_BODY_SHA256 = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855";
  public static final String UNSIGNED_PAYLOAD = "UNSIGNED-PAYLOAD";
  public static final String X_OP_AUTHORIZATION_HDR = "X-OP-Authorization";
  public static final String X_OP_DATE_HDR = "X-OP-Date";
  public static final String X_OP_EXPIRES_HDR = "X-OP-Expires";
  public static final String SCHEME = "OWS1";
  public static final String ALGORITHM = "OWS1-HMAC-SHA256";
  public static final String TERMINATOR = "ows1_request";
  public static final String PARTNER = "WITHOUTAMOUNT";
  public static final String PARTNER_HASH_CODE = "A57525892B2E41A8845E210BF0114BA8";
  public static final String DOMAIN_PREFIX = "https://dev.onepay.vn";
  public static final String URL_PREFIX = "/paycollect/api/v1";
  public static final DateFormat yyyyMMdd = new SimpleDateFormat("yyyyMMdd");
  public static final DateFormat yyyyMMddTHHmmssZ = new SimpleDateFormat("yyyyMMdd'T'HHmmss'Z'");
  public static final DateFormat yyyy_MM_ddTHH_mm_ssZ = new SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ss'Z'");
  private String accessKeyId;
  private String secretAccessKey;
  private String region;
  private String service;
  private String httpMethod;
  private String uri;
  private Map<String, Object> queryParameters;
  private Map<String, Object> signedHeader;
  private byte[] payload;
  private Date timeStamp;
  private int expires;
  static {
    yyyyMMdd.setTimeZone(TimeZone.getTimeZone("UTC"));
    yyyyMMddTHHmmssZ.setTimeZone(TimeZone.getTimeZone("UTC"));
  }

  public Authorization(String accessKeyId, String secretAccessKey, String region, String service, String httpMethod,
      String uri, Map<String, Object> queryParameters, Map<String, Object> signedHeader, byte[] payload, Date timeStamp,
      int expires) {
    this.accessKeyId = accessKeyId;
    this.secretAccessKey = secretAccessKey;
    this.region = region;
    this.service = service;
    this.httpMethod = httpMethod;
    this.uri = uri;
    this.queryParameters = queryParameters;
    this.signedHeader = signedHeader;
    this.payload = payload;
    this.timeStamp = timeStamp;
    this.expires = expires;
  }

  public String sign() {
    try {
      String canonicalUri = uriEncode(this.uri, false);
      StringBuilder canonicalQueryString = new StringBuilder();

      for (Map.Entry<String, Object> entry : queryParameters.entrySet()) {
        String key = entry.getKey();
        String value = entry.getValue().toString();
        if (canonicalQueryString.length() > 0) {
          canonicalQueryString.append("&");
        }
        canonicalQueryString.append(uriEncode(key, true)).append("=").append(uriEncode(value, true));
      }

      StringBuilder canonicalHeaders = new StringBuilder();
      StringBuilder buf = new StringBuilder();

      for (Map.Entry<String, Object> entry : signedHeader.entrySet()) {
        String key = entry.getKey();
        String value = entry.getValue().toString();
        canonicalHeaders.append(key.toLowerCase()).append(":").append(value.trim()).append("\n");
        if (buf.length() > 0) {
          buf.append(";");
        }
        buf.append(key.toLowerCase());
      }

      String signedHeaderNames = buf.toString();

      String hashedPayload = this.payload != null
          ? (this.payload.length > 0 ? hex(sha256Hash(this.payload))
              : EMPTY_BODY_SHA256)
          : UNSIGNED_PAYLOAD;

      String canonicalRequest = this.httpMethod + "\n" + canonicalUri + "\n" + canonicalQueryString.toString() + "\n"
          + canonicalHeaders.toString() + "\n" + signedHeaderNames + "\n" + hashedPayload;

      String timeStampIso = Util.format(yyyyMMddTHHmmssZ, this.timeStamp);

      String scope = Util.format(yyyyMMdd, this.timeStamp) + "/" + this.region + "/" + this.service + "/" + TERMINATOR;

      String stringToSign = ALGORITHM + "\n" + timeStampIso + "\n" + scope + "\n" + hex(sha256Hash(canonicalRequest));

      byte[] dateKey = hmacSha256(SCHEME + this.secretAccessKey, Util.format(yyyyMMdd, this.timeStamp));

      byte[] dateRegionKey = hmacSha256(dateKey, this.region);

      byte[] dateRegionServiceKey = hmacSha256(dateRegionKey, this.service);

      byte[] signingKey = hmacSha256(dateRegionServiceKey, TERMINATOR);

      String signature = hex(hmacSha256(signingKey, stringToSign));

      String credential = this.accessKeyId + "/" + scope;

      String ows = ALGORITHM + " Credential=" + credential + ",SignedHeaders=" + signedHeaderNames + ",Signature="
          + signature;

      System.out.println("canonicalRequest: " + canonicalRequest);
      System.out.println("stringToSign: " + stringToSign);
      System.out.println("dateKey: " + hex(dateKey));
      System.out.println("dateRegionKey: " + hex(dateRegionKey));
      System.out.println("dateRegionServiceKey: " + hex(dateRegionServiceKey));
      System.out.println("signingKey: " + hex(signingKey));
      System.out.println("signature: " + signature);

      return ows;
    } catch (Exception exception) {
      System.out.println(exception.getMessage());
      return null;
    }

  }

  private static byte[] hmacSha256(String key, String data) throws Exception {
    return hmacSha256(key.getBytes("UTF-8"), data);
  }

  private static byte[] hmacSha256(byte[] key, String data) throws Exception {
    SecretKeySpec signingKey = new SecretKeySpec(key, "HMACSHA256");
    Mac mac = Mac.getInstance("HMACSHA256");
    mac.init(signingKey);
    return mac.doFinal(data.getBytes("UTF-8"));
  }

  private static byte[] sha256Hash(String data) throws Exception {
    return sha256Hash(data.getBytes("UTF-8"));
  }

  private static byte[] sha256Hash(byte[] data) throws Exception {
    MessageDigest md = MessageDigest.getInstance("SHA-256");
    md.update(data);
    return md.digest();
  }

  private static String hex(byte[] data) {
    StringBuilder sb = new StringBuilder();
    byte[] var2 = data;
    int var3 = data.length;

    for (int var4 = 0; var4 < var3; ++var4) {
      byte b = var2[var4];
      sb.append(String.format("%02x", b & 255));
    }

    return sb.toString();
  }

  private static String uriEncode(String data, boolean encodeSlash) throws Exception {
    StringBuilder sb = new StringBuilder();
    byte[] var3 = data.getBytes("UTF-8");
    int var4 = var3.length;

    for (int var5 = 0; var5 < var4; ++var5) {
      byte ch = var3[var5];
      if (ch >= 65 && ch <= 90 || ch >= 97 && ch <= 122 || ch >= 48 && ch <= 57 || ch == 95 || ch == 45 || ch == 126
          || ch == 46 || ch == 47 && !encodeSlash) {
        sb.append(Character.toChars(ch));
      } else {
        sb.append("%").append(String.format("%02X", ch & 255));
      }
    }

    return sb.toString();
  }
}
