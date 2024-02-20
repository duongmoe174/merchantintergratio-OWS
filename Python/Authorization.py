import datetime
import hashlib
import hmac
import urllib.parse
import Util
import json
from datetime import datetime

SCHEME = 'OWS1'
ALGORITHM = 'OWS1-HMAC-SHA256'
TERMINATOR = 'ows1_request'
EMPTY_BODY_SHA256 = 'e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855'
UNSIGNED_PAYLOAD = "UNSIGNED-PAYLOAD"

class Authorizations:
    def __init__(self,
        access_key_id,
        secret_key,
        region,
        service,
        http_method,
        uri,
        query_parameters: dict,
        singed_headers: dict,
        payload: bytes,
        time_stamp,
        expires,
    ):
        self.access_key_id = access_key_id
        self.secret_key = secret_key
        self.region = region
        self.service = service
        self.http_method = http_method
        self.uri = uri
        self.query_parameters = query_parameters
        self.singed_headers = singed_headers
        self.payload = payload
        self.time_stamp = time_stamp
        self.expires = expires
        
    def sign (self):
        canonical_uri = uri_encode(self.uri, False)
        canonical_query_string = ""
        for key, value in self.query_parameters.items():
            if (len(canonical_query_string) > 0):
                canonical_query_string += "&"
            canonical_query_string += uri_encode(str(key), True) + "=" + uri_encode(str(value), True)
            
        canonical_headers = ""
        buf = ""
                
        for key, value in self.singed_headers.items():
            canonical_headers += str(key).lower() + ":" + str(value).strip() + "\n"
            if (len(buf) > 0):
                buf += ";"
            buf += str(key).lower()
        signed_header_name = str(buf)
        
        hashed_payload = ""
        if (self.payload != None):
            if (len(self.payload) > 0):
                hashed_payload += sha256_hash(self.payload)
            else:
                hashed_payload += EMPTY_BODY_SHA256
        else:
            hashed_payload += UNSIGNED_PAYLOAD
        
        canonical_request = self.http_method + "\n" + canonical_uri + "\n" + canonical_query_string + "\n" + canonical_headers + "\n" + signed_header_name + "\n" + hashed_payload
        
        time_stamp_iso = Util.formart_iso_time(self.time_stamp)
        time_stamp_yyyymmdd = Util.formart_yyyymmdd_time(self.time_stamp)
        
        scope = time_stamp_yyyymmdd + "/" + self.region + "/" + self.service + "/" + TERMINATOR;
        
        string_to_sign = ALGORITHM + "\n" + time_stamp_iso + "\n" + scope + "\n" + sha256_hash(Util.get_bytes_utf_8(canonical_request))
        
        date_key = hmac_sha256_hash(Util.get_bytes_utf_8(SCHEME + self.secret_key), Util.formart_yyyymmdd_time(self.time_stamp))
        
        date_region_key = hmac_sha256_hash(date_key, self.region)
        
        date_region_service_key = hmac_sha256_hash(date_region_key, self.service)
        
        signing_key = hmac_sha256_hash(date_region_service_key, TERMINATOR)
        
        signature = hmac_sha256_hash(signing_key, string_to_sign).hex()
        
        credential = self.access_key_id + '/' + scope
        
        print("canonical_request: " + canonical_request)
        print("string_to_sign: " + string_to_sign)
        print("date_key: " + date_key.hex())
        print("date_region_key: " + date_region_key.hex())
        print("date_region_service_key: " + date_region_service_key.hex())
        print("signing_key: " + signing_key.hex())
        print("signature: " + signature)
      
        return ALGORITHM + ' Credential=' + credential + ',SignedHeaders=' + signed_header_name + ',Signature=' + signature
        
        
            
def uri_encode(data: str, encode_slash):
    if encode_slash:
        return urllib.parse.quote(data.encode("utf-8"), safe="~")
    else:
        return urllib.parse.quote(data.encode("utf-8"), safe="~/")

def hmac_sha256_hash(key: str, msg: str):
    return hmac.new(key, Util.get_bytes_utf_8(msg), hashlib.sha256).digest()

def sha256_hash (data):
    sha256_hash_code = hashlib.sha256()
    sha256_hash_code.update(data)
    return sha256_hash_code.hexdigest()

