import Authorization
import Util
import json
from datetime import datetime
import time

PARTNER = "DUONGTT"
ACCESS_KEY_ID = "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA"
DOMAIN_PREFIX = "https://dev.onepay.vn"
URL_PREFIX = "/paycollect/api/v1"
        
def call_create_user ():
    time_stamp = datetime.now()
    time_stamp_iso = Util.formart_iso_time(time_stamp)    
    reference = "TEST" + str(round(time.time() * 1000))
    headers = {
        "X-OP-Date": time_stamp_iso,
        "X-OP-Expires": "3600"
    }
    json_body = {
        'name':'Duongtt',
        'gender':'male',
        'address':'So 1 Viet Nam',
        'mobile_number':'0367573988',
        'email':'duongtt@onepay.vn',
        'id_card':'034097997463',
        'issue_date':'11/21/2015 12:00:00 AM',
        'issue_by':'CA Ha Noi',
        'bank_id':'BIDVVNVX',
        'description':'test 1'
    }
    json_data = json.dumps(json_body)
    print(json_data)
    query_parameter = {}
    uri = URL_PREFIX + "/partners/" + PARTNER + "/users/" + reference
    
    auth = Authorization.Authorizations(PARTNER, ACCESS_KEY_ID, "onepay", "paycollect", "PUT",
        uri, query_parameter, headers, Util.get_bytes_utf_8(json_data), time, 3600);
    
    auth_string = auth.sign()
    
    url = DOMAIN_PREFIX + uri
    
    header_request = {
        'X-OP-Date' : time_stamp_iso,
        'X-OP-Authorization': auth_string,
        'X-OP-Expires': "3600",
        'Content-Type' : str(len(json_data))
    }
    Util.call_put_request(url, json_body, header_request)
    

def call_get_user ():
    time_stamp = datetime.now()
    time_stamp_iso = Util.formart_iso_time(time_stamp)    
    reference = "TEST1701681908871"
    headers = {
        "X-OP-Date": time_stamp_iso,
        "X-OP-Expires": "3600"
    }
    data_send =""
    query_parameter = {}
    uri = URL_PREFIX + "/partners/" + PARTNER + "/users/" + reference
    
    auth = Authorization.Authorizations(PARTNER, ACCESS_KEY_ID, "onepay", "paycollect", "GET",
        uri, query_parameter, headers, Util.get_bytes_utf_8(data_send), time, 3600);
    
    auth_string = auth.sign()
    
    print (auth_string)

    url = DOMAIN_PREFIX + uri
    
    header_request = {
        'X-OP-Date' : time_stamp_iso,
        'X-OP-Authorization': auth_string,
        'X-OP-Expires': "3600"
    }
    Util.call_get_request(url, header_request)
    
def call_batchs():
    time_stamp = datetime.now()
    time_stamp_iso = Util.formart_iso_time(time_stamp)    
    reference = "TEST" + str(round(time.time() * 1000))
    headers = {
        "X-OP-Date": time_stamp_iso,
        "X-OP-Expires": "3600"
    }
    json_body = [
                    {
                        'name': "user",
                        'do_on': "alaways",
                        'method': "PUT",
                        'href': "/partners/"+PARTNER+"/users/"+reference,
                        'body': {
                            'name': "Duong create acc and inv",
                            'gender': "male",
                            'address': "12 hn",
                            'mobile_number': "0987654321",
                            'email': "test@gmail.com",
                            'id_card': "034097006589",
                            'issue_date': "11/21/2015 12:00:00 AM",
                            'issue_by': "CA. HA noi",
                            'bank_id': "BIDVVNVX",
                            'description': "Duong 3k lan 1",
                        },
                    },
                    {
                        'name': "invoice",
                        'do_on': "201",
                        'method': "PUT",
                        'href': "/partners/"+PARTNER+"/users/"+reference+"/invoices/"+reference,
                        'body': {
                            'amount': "1000",
                            'description': "Duong 3k lan 1"
                        },
                    },
                ];
    json_data = json.dumps(json_body)
    print(json_data)
    query_parameter = {}
    uri = URL_PREFIX + "/batchs"
    
    auth = Authorization.Authorizations(PARTNER, ACCESS_KEY_ID, "onepay", "paycollect", "POST",
        uri, query_parameter, headers, Util.get_bytes_utf_8(json_data), time, 3600);
    
    auth_string = auth.sign()
    
    url = DOMAIN_PREFIX + uri
    
    header_request = {
        'X-OP-Date' : time_stamp_iso,
        'X-OP-Authorization': auth_string,
        'X-OP-Expires': "3600",
        'Content-Type' : str(len(json_data))
    }
    Util.call_post_request(url, json_body, header_request)
    
def verify_ows_ipn ():
    # Authorization IPN Debug: {canonicalRequest=PUT
    # https%3A//webhook.site/be30d370-f469-4db6-bfc2-14c50c72b7f4%3Fid%3DTCLFE85427631D6D620

    # x-op-date:20231211T092506Z
    # x-op-expires:60000

    # x-op-date;x-op-expires
    # b1a2b8485c3601640b87e15a9a8c1114a50a105c6f5103c3ce317f18712fdbbe, stringToSign=OWS1-HMAC-SHA256
    # 20231211T092506Z
    # 20231211/onepay/paycollect/ows1_request
    # 2a5a2157ed278822ee21cdedf94c0b8dcea7ab45164d866a323055aab6c02659, 
    # dateKey=82be7b86b51f62e8b4d980384346f918402f4fb43d9ddefb38060f059f47a6c3, 
    # dateRegionKey=97f7ebdd7fb4e59045644648c581fb89fdb1cc7d535e1d97bfb9447edd47fe4b, 
    # dateRegionServiceKey=2ce0894ec3547ef501b1ab94e79ca787db5c398631a8109ec5b0cfd0f80b3219, 
    # signingKey=afb055ad4325599de733fea1583604a68a87e9be27e92923420c6d405fcc4c28}
    request_header = {
    "X-OP-Date": "20231211T092506Z",
    "X-OP-Expires": "60000",
    "X-OP-Authorization":
      "OWS1-HMAC-SHA256 Credential=DUONGTT/20231211/onepay/paycollect/ows1_request,SignedHeaders=x-op-date;x-op-expires,Signature=9cc2656195cb72032d32dca9055a88bfc1515422f9799eec45b98217612b993c",
    "Content-Length": "374",
    "Content-type": "application/json",
    "Accept": "application/json",
    };
    request_op_date = request_header["X-OP-Date"]
    request_op_expires = request_header["X-OP-Expires"]
    request_op_auth = request_header["X-OP-Authorization"]
    
    request_content = {"bank_txn_ref":"BILDR9HC6ZPk64RlJCi","create_time":"2023-12-11 16:28:04","state":"Successful","amount":"1000","remark":"chuyen tien","currency":"VND","user":{"id":"USRBAEBC4737BCCE99E","reference":"1702286519289","name":"Duongtt"},"account":{"id":"ACC4EB3B682706F80D7","account_number":"0000000000109990","bank_name":"BIDV","swift_code":"BIDVVNVX"},"merchant_id":"DUONGTT"}
    json_string = json.dumps(request_content, separators=(',', ':'))
    request_url = "https://webhook.site/be30d370-f469-4db6-bfc2-14c50c72b7f4?id=TCLFE85427631D6D620"
    
    headers_sign = {
        "X-OP-Date": request_op_date,
        "X-OP-Expires": request_op_expires
    }
    
    time_stamp = Util.parse_iso_string_to_date(str(request_op_date))
    
    query_parameter = {}
    
    auth = Authorization.Authorizations(PARTNER, ACCESS_KEY_ID, "onepay", "paycollect", "PUT",
        request_url, query_parameter, headers_sign, Util.get_bytes_utf_8(json_string), time_stamp, request_op_expires);
    
    auth_string = auth.sign();
    
    if (request_op_auth == auth_string):
        print ("========== VALID ==========")
    else:
        print ("========== INVALID ==========")