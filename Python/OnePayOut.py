import Authorization
import Util
import json
from datetime import datetime
import time
from urllib.parse import quote


PARTNER = "TESTPAYOUT"
PARTNER_KEY = "4E3BD3520CDCDC71D733227129B9D512"
DOMAIN_PREFIX = "https://dev.onepay.vn"
URL_PREFIX = "/onepayout/api/v1"

def get_account_info ():
    time_stamp = datetime.now()
    time_stamp_iso = Util.formart_iso_time(time_stamp)    
    request_id = "" + str(round(time.time() * 1000))
    header_sign = {
        "Accept" : "application/json",
        "Content-Type" : "application/json",
        "X-OP-Date": time_stamp_iso,
        "X-OP-Expires" : "3600"
    }
    
    query_param_map = {
        "request_id" : request_id,
        "swift_code" : "ICBVVNVX",
        "amount" : "10000",
        "account_id" : "666859312888",
        "account_number": "103000614434"
    }
    
    sort_query_param_map = Util.sort_param(query_param_map)
    
    query_parameters = {}
    query_after = "?"
    
    for key, value in sort_query_param_map.items():
        query_parameters[key] = quote(value, encoding='utf-8')
        query_after = query_after + key + "=" + quote(value, encoding='utf-8') + "&"
    
    uri = URL_PREFIX + "/customers"
    
    content = ""
    
    auth = Authorization.Authorizations(PARTNER, PARTNER_KEY, "onepay", "onepayout", "GET", uri, query_parameters, header_sign, Util.get_bytes_utf_8(content), time, 3600);
        
    auth_string = auth.sign()
    
    url_request = DOMAIN_PREFIX + uri + query_after
    
    header_request = {
        "Accept": "application/json",
        "Content-Type" : "application/json",
        "X-OP-Date" : time_stamp_iso,
        "X-OP-Authorization" : auth_string,
        "X-OP-Expires" : "3600"
    }
    
    print(url_request)
    print(query_parameters)
    
    Util.call_get_request(url_request, header_request)
