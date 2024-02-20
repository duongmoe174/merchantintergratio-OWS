const Authorization = require("./Authorization");
const util = require("./util");
const DOMAIN_PREFIX = "https://dev.onepay.vn";
const URL_PREFIX = "/paycollect/api/v1";
const PARTNER = "DUONGTT";
const PARTNER_KEY = "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA";

function callCreateUser() {
  let time = new Date();
  let isoTime = util.formatToISOString(time);

  let reference = "TEST_" + time.getTime();
  let headers = {
    "X-OP-Date": isoTime,
    "X-OP-Expires": "3600",
  };
  let dataJson = {
    name: "Duongtt",
    gender: "male",
    address: "So 1 Viet Nam",
    mobile_number: "0367573988",
    email: "duongtt@onepay.vn",
    id_card: "034097997463",
    issue_date: "11/21/2015 12:00:00 AM",
    issue_by: "CA Ha Noi",
    bank_id: "BIDVVNVX",
    description: "test 1",
  };

  let queryParameter = new Map();
  let data = JSON.stringify(dataJson);
  let uri = URL_PREFIX + "/partners/" + PARTNER + "/users/" + reference;
  let headerMap = util.jsonObjectToMap(headers);
  const textEncoder = new TextEncoder();
  const byteArray = textEncoder.encode(data);
  let auth = new Authorization(
    PARTNER,
    PARTNER_KEY,
    "onepay",
    "paycollect",
    "PUT",
    uri,
    queryParameter,
    headerMap,
    byteArray,
    time,
    3600
  );

  let headersReq = {
    "X-OP-Date": isoTime,
    "X-OP-Authorization": auth.sign(),
    "X-OP-Expires": 3600,
    "Content-Length": data.length + "",
    "Content-Type": "application/json",
  };
  let urlReq = DOMAIN_PREFIX + uri;
  util.makePutRequest(urlReq, dataJson, headersReq);
}

function callGetUser() {
  let time = new Date();
  let isoTime = util.formatToISOString(time);

  let reference = "TEST_1703222181559";
  let headers = {
    "X-OP-Date": isoTime,
    "X-OP-Expires": 3600,
  };
  let queryParameter = new Map();
  let data = "";
  let uri = URL_PREFIX + "/partners/" + PARTNER + "/users/" + reference;
  let headerMap = util.jsonObjectToMap(headers);
  const textEncoder = new TextEncoder();
  const byteArray = textEncoder.encode(data);
  let auth = new Authorization(
    PARTNER,
    PARTNER_KEY,
    "onepay",
    "paycollect",
    "GET",
    uri,
    queryParameter,
    headerMap,
    byteArray,
    time,
    3600
  );

  let headersReq = {
    "X-OP-Date": isoTime,
    "X-OP-Authorization": auth.sign(),
    "X-OP-Expires": "3600",
  };
  let urlReq = DOMAIN_PREFIX + uri;
  util.makeGetRequest(urlReq, headersReq);
}

function callBatchs() {
  let time = new Date();
  let isoTime = util.formatToISOString(time);

  let reference = "TEST_" + time.getTime();
  let headers = {
    "X-OP-Date": isoTime,
    "X-OP-Expires": "3600",
  };

  let dataJson = [
    {
      name: "user",
      do_on: "alaways",
      method: "PUT",
      href: "/partners/" + PARTNER + "/users/" + reference,
      body: {
        name: "Duong create acc and inv",
        gender: "male",
        address: "12 hn",
        mobile_number: "0987654321",
        email: "test@gmail.com",
        id_card: "034097006589",
        issue_date: "11/21/2015 12:00:00 AM",
        issue_by: "CA. HA noi",
        bank_id: "BIDVVNVX",
        description: "Duong 3k lan 1",
      },
    },
    {
      name: "invoice",
      do_on: "201",
      method: "PUT",
      href:
        "/partners/" +
        PARTNER +
        "/users/" +
        reference +
        "/invoices/" +
        reference,
      body: { amount: "1000", description: "Duong 3k lan 1" },
    },
  ];

  let queryParameter = new Map();
  let data = JSON.stringify(dataJson);
  let uri = URL_PREFIX + "/batchs";
  let headerMap = util.jsonObjectToMap(headers);
  const textEncoder = new TextEncoder();
  const byteArray = textEncoder.encode(data);
  let auth = new Authorization(
    PARTNER,
    PARTNER_KEY,
    "onepay",
    "paycollect",
    "POST",
    uri,
    queryParameter,
    headerMap,
    byteArray,
    time,
    3600
  );

  let headersReq = {
    "X-OP-Date": isoTime,
    "X-OP-Authorization": auth.sign(),
    "X-OP-Expires": 3600,
    "Content-Length": data.length + "",
    "Content-Type": "application/json",
  };
  let urlReq = DOMAIN_PREFIX + uri;
  util.makePostRequest(urlReq, dataJson, headersReq);
}

function verifyOWSIPN() {
  /*
            Authorization IPN Debug: {canonicalRequest=PUT
            https%3A//webhook.site/be30d370-f469-4db6-bfc2-14c50c72b7f4%3Fid%3DTCLFE85427631D6D620

            x-op-date:20231211T092506Z
            x-op-expires:60000

            x-op-date;x-op-expires
            b1a2b8485c3601640b87e15a9a8c1114a50a105c6f5103c3ce317f18712fdbbe, 
            stringToSign=OWS1-HMAC-SHA256
            20231211T092506Z
            20231211/onepay/paycollect/ows1_request
            2a5a2157ed278822ee21cdedf94c0b8dcea7ab45164d866a323055aab6c02659, 
            dateKey=82be7b86b51f62e8b4d980384346f918402f4fb43d9ddefb38060f059f47a6c3, 
            dateRegionKey=97f7ebdd7fb4e59045644648c581fb89fdb1cc7d535e1d97bfb9447edd47fe4b, 
            dateRegionServiceKey=2ce0894ec3547ef501b1ab94e79ca787db5c398631a8109ec5b0cfd0f80b3219, 
            signingKey=afb055ad4325599de733fea1583604a68a87e9be27e92923420c6d405fcc4c28}

  */

  let requestHeader = {
    "X-OP-Date": "20231211T092506Z",
    "X-OP-Expires": "60000",
    "X-OP-Authorization":
      "OWS1-HMAC-SHA256 Credential=DUONGTT/20231211/onepay/paycollect/ows1_request,SignedHeaders=x-op-date;x-op-expires,Signature=9cc2656195cb72032d32dca9055a88bfc1515422f9799eec45b98217612b993c",
    "Content-Length": "374",
    "Content-type": "application/json",
    Accept: "application/json",
  };

  let requetsAuthorization = requestHeader["X-OP-Authorization"];

  let stringContent =
    '{"bank_txn_ref":"BILDR9HC6ZPk64RlJCi","create_time":"2023-12-11 16:28:04","state":"Successful","amount":"1000","remark":"chuyen tien","currency":"VND","user":{"id":"USRBAEBC4737BCCE99E","reference":"1702286519289","name":"Duongtt"},"account":{"id":"ACC4EB3B682706F80D7","account_number":"0000000000109990","bank_name":"BIDV","swift_code":"BIDVVNVX"},"merchant_id":"DUONGTT"}';
  let jsonContent = {
    bank_txn_ref: "BILDR9HC6ZPk64RlJCi",
    create_time: "2023-12-11 16:28:04",
    state: "Successful",
    amount: "1000",
    remark: "chuyen tien",
    currency: "VND",
    user: {
      id: "USRBAEBC4737BCCE99E",
      reference: "1702286519289",
      name: "Duongtt",
    },
    account: {
      id: "ACC4EB3B682706F80D7",
      account_number: "0000000000109990",
      bank_name: "BIDV",
      swift_code: "BIDVVNVX",
    },
    merchant_id: "DUONGTT",
  };

  let data = JSON.stringify(jsonContent);
  const textEncoder = new TextEncoder();
  const byteArray = textEncoder.encode(data);

  let requestURL =
    "https://webhook.site/be30d370-f469-4db6-bfc2-14c50c72b7f4?id=TCLFE85427631D6D620";

  let queryParameter = new Map();
  let headerSign = {
    "X-OP-Date": requestHeader["X-OP-Date"],
    "X-OP-Expires": requestHeader["X-OP-Expires"],
  };
  let headerMap = util.jsonObjectToMap(headerSign);
  let time = util.parseDateString(requestHeader["X-OP-Date"]);

  let calAuth = new Authorization(
    PARTNER,
    PARTNER_KEY,
    "onepay",
    "paycollect",
    "PUT",
    requestURL,
    queryParameter,
    headerMap,
    byteArray,
    time,
    requestHeader["X-OP-Expires"]
  );
  if (calAuth.sign() == requetsAuthorization) {
    console.log("=========VALID=========");
  } else {
    console.log("=========INVALID=========");
  }
}

module.exports = {
  callBatchs,
  callCreateUser,
  callGetUser,
  verifyOWSIPN,
};
