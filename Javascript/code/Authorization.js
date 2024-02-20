const crypto = require("crypto");
const util = require("./util");

const EMPTY_BODY_SHA256 =
  "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855";
const UNSIGNED_PAYLOAD = "UNSIGNED-PAYLOAD";
const SCHEME = "OWS1";
const ALGORITHM = "OWS1-HMAC-SHA256";
const TERMINATOR = "ows1_request";

class Authorization {
  constructor(
    accessKeyId,
    secretAccessKey,
    region,
    service,
    httpMethod,
    uri,
    queryParameters,
    signedHeaders,
    payload,
    dateTime,
    expires
  ) {
    this.accessKeyId = accessKeyId;
    this.secretAccessKey = secretAccessKey;
    this.timeStamp = dateTime;
    this.region = region;
    this.service = service;
    this.httpMethod = httpMethod;
    this.uri = uri;
    this.queryParameters = queryParameters;
    this.signedHeaders = signedHeaders;
    this.payload = payload;
    this.expires = expires;
    this.sign();
  }

  sign() {
    const canonicalUri = this.uriEncode(this.uri, false);
    let canonicalQueryString = "";
    for (const [key, value] of this.queryParameters) {
      if (canonicalQueryString.length > 0) {
        canonicalQueryString += "&";
      }
      canonicalQueryString +=
        this.uriEncode(key, true) + "=" + this.uriEncode(value, true);
    }

    let canonicalHeaders = "";
    let buf = "";
    for (const [key, value] of this.signedHeaders) {
      canonicalHeaders +=
        key.toLowerCase() + ":" + value.toString().trim() + "\n";
      if (buf.length > 0) {
        buf += ";";
      }
      buf += key.toLowerCase();
    }

    let signedHeaderNames = buf;

    let payloadData = this.payload;

    let hashedPayload = "";
    if (payloadData != null) {
      if (payloadData.length > 0) {
        hashedPayload += this.hex(this.sha256Hash(payloadData));
      } else {
        hashedPayload += EMPTY_BODY_SHA256;
      }
    } else {
      hashedPayload += UNSIGNED_PAYLOAD;
    }
    let canonicalRequest =
      this.httpMethod +
      "\n" +
      canonicalUri +
      "\n" +
      canonicalQueryString +
      "\n" +
      canonicalHeaders +
      "\n" +
      signedHeaderNames +
      "\n" +
      hashedPayload;

    let timeStamp = util.formatToISOString(this.timeStamp);

    let scope =
      util.formatDateToYYYYMMDD(this.timeStamp) +
      "/" +
      this.region +
      "/" +
      this.service +
      "/" +
      TERMINATOR;

    let stringToSign =
      ALGORITHM +
      "\n" +
      timeStamp +
      "\n" +
      scope +
      "\n" +
      this.hex(this.sha256Hash(canonicalRequest));

    let dateKey = this.hmacSha256(
      SCHEME + this.secretAccessKey,
      util.formatDateToYYYYMMDD(this.timeStamp)
    );
    let dateRegionKey = this.hmacSha256(dateKey, this.region);
    let dateRegionServiceKey = this.hmacSha256(dateRegionKey, this.service);
    let signingKey = this.hmacSha256(dateRegionServiceKey, TERMINATOR);
    let signature = this.hex(this.hmacSha256(signingKey, stringToSign));
    console.log("canonicalRequest: " + canonicalRequest);
    console.log("string to sign: " + stringToSign);
    console.log("dateKey: " + this.hex(dateKey));
    console.log("dateRegionKey: " + this.hex(dateRegionKey));
    console.log("dateRegionServiceKey: " + this.hex(dateRegionServiceKey));
    console.log("signingKey: " + this.hex(signingKey));
    console.log("signature: " + signature);
    let credential = this.accessKeyId + "/" + scope;
    return (
      ALGORITHM +
      " Credential=" +
      credential +
      ",SignedHeaders=" +
      signedHeaderNames +
      ",Signature=" +
      signature
    );
  }

  uriEncode(data, encodeSlash) {
    let sb = "";
    for (const ch of Buffer.from(data, "utf-8")) {
      if (
        (ch >= 65 && ch <= 90) ||
        (ch >= 97 && ch <= 122) ||
        (ch >= 48 && ch <= 57) ||
        ch === 95 ||
        ch === 45 ||
        ch === 126 ||
        ch === 46 ||
        (ch === 47 && !encodeSlash)
      ) {
        sb += String.fromCharCode(ch);
      } else {
        sb += `%${ch.toString(16).toUpperCase()}`;
      }
    }
    return sb;
  }

  hmacSha256(key, data) {
    const hmac = crypto.createHmac("sha256", key);
    hmac.update(data, "utf8");
    return hmac.digest();
  }

  sha256Hash(data) {
    const hash = crypto.createHash("sha256");
    hash.update(data, "utf8");
    return hash.digest();
  }

  hex(data) {
    let sb = "";
    for (const element of data) {
      const hexByte = element.toString(16);
      sb += (hexByte.length === 1 ? "0" : "") + hexByte;
    }
    return sb;
  }
}

module.exports = Authorization;
