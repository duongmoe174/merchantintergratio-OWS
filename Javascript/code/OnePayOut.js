const Authorization = require("./Authorization");
const util = require("./util");

const DOMAIN_PREFIX = "https://dev.onepay.vn";
const URL_PREFIX = "/onepayout/api/v1";
const PARTNER = "TESTPAYOUT";
const PARTNER_KEY = "4E3BD3520CDCDC71D733227129B9D512";

function getAccountInfo() {
  let time = new Date();
  let isoTime = util.formatToISOString(time);

  let requestId = time.getTime() + "";

  let signedHeaders = new Map();
  signedHeaders.set("Accept", "application/json");
  signedHeaders.set("Content-Type", "application/json");
  signedHeaders.set("X-OP-Date", isoTime);
  signedHeaders.set("X-OP-Expires", "3600");

  let queryParamsMap = {
    request_id: requestId,
    swift_code: "ICBVVNVX",
    amount: "10000",
    account_id: "666859312888",
    account_number: "103000614434",
  };

  let sortedqueryParamsMap = util.sortObj(queryParamsMap);
  let queryParameters = new Map();
  let queryAfter = "?";

  for (const key in sortedqueryParamsMap) {
    const element = sortedqueryParamsMap[key];
    queryParameters.set(key, encodeURIComponent(element));
    queryAfter = queryAfter + key + "=" + encodeURIComponent(element) + "&";
  }
  let uri = URL_PREFIX + "/customers";
  let content = "";
  const textEncoder = new TextEncoder();
  const byteArray = textEncoder.encode(content);

  let auth = new Authorization(
    PARTNER,
    PARTNER_KEY,
    "onepay",
    "onepayout",
    "GET",
    uri,
    queryParameters,
    signedHeaders,
    byteArray,
    time,
    3600
  );

  let headerRequest = {
    Accept: "application/json",
    "Content-Type": "application/json",
    "X-OP-Date": isoTime,
    "X-OP-Authorization": auth.sign(),
    "X-OP-Expires": "3600",
  };

  let requestUrl = DOMAIN_PREFIX + uri + queryAfter;
  util.makeGetRequest(requestUrl, headerRequest);
}

module.exports = {
  getAccountInfo,
};
