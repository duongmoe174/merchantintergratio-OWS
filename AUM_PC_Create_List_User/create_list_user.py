import pandas as pd
import unidecode
from datetime import datetime
import time
import Util
import Authorization
import json

# moi truong that
# DOMAIN_PREFIX = "https://onepay.vn"
# PARTNER = "OP_AUM1"
# ACCESS_KEY_ID = "57659650BA4CDCFFC324CA4F9E43086B"

# moi truong dev
# DOMAIN_PREFIX = "https://dev.onepay.vn"
# PARTNER = "TEST_AUM"
# ACCESS_KEY_ID = "A57525892B2E40A8845E201BF0114BA7"

PARTNER = "TEST_AUM"
ACCESS_KEY_ID = "A57525892B2E40A8845E201BF0114BA7"
DOMAIN_PREFIX = "https://dev.onepay.vn"
URL_PREFIX = "/paycollect/api/v1"

# duong dan doc file excel
PATH_READ_EXCEL = "E:\\MerchantImplementation\\OnePayOWS\\resource\\new1.xlsx"

# duong dan xuat file excel
PATH_EXPORT_EXCEL = "E:\\MerchantImplementation\\OnePayOWS\\resource\\new2.xlsx"


def call_create_user_aum(makh: str, masv: str, ho_va_ten_dem: str, ten_sv: str):
    time_stamp = datetime.now()
    time_stamp_iso = Util.formart_iso_time(time_stamp)

    headers = {"X-OP-Date": time_stamp_iso, "X-OP-Expires": "3600"}
    json_body = {
        "name": ho_va_ten_dem + ten_sv,
        "bank_id": "BIDVVNVX",
        "description": masv,
    }
    json_data = json.dumps(json_body)
    print(json_data)
    query_parameter = {}
    uri = URL_PREFIX + "/partners/" + PARTNER + "/users/" + makh

    auth = Authorization.Authorizations(
        PARTNER,
        ACCESS_KEY_ID,
        "onepay",
        "paycollect",
        "PUT",
        uri,
        query_parameter,
        headers,
        Util.get_bytes_utf_8(json_data),
        time,
        3600,
    )

    auth_string = auth.sign()

    url = DOMAIN_PREFIX + uri

    header_request = {
        "X-OP-Date": time_stamp_iso,
        "X-OP-Authorization": auth_string,
        "X-OP-Expires": "3600",
        "Content-Type": str(len(json_data)),
    }
    response = Util.call_put_request(url, json_body, header_request)
    return response


# Doc file Excel, khong dat ten cho cot
df = pd.read_excel(PATH_READ_EXCEL)
df_filled = df.fillna("")
# Gop du lieu tu cot 2, 3 va 4 thanh mot dictionary cho moi dong
column_1_4_subset = df_filled.iloc[0:, 1:5].to_dict(orient="index")
# bỏ dấu tiếng Việt
data = {}
for key, value in column_1_4_subset.items():
    new_key = unidecode.unidecode(str(key))  # Loại bỏ dấu từ key
    new_value = {}
    for k, v in value.items():
        if isinstance(v, str):
            new_value[unidecode.unidecode(k)] = unidecode.unidecode(
                v
            )  # Loại bỏ dấu từ key và value
        else:
            new_value[unidecode.unidecode(k)] = v
    data[new_key] = new_value
    # Hien thi ket qua
    # print(data)

# tao user va xuat file excel
i = 0
for key, value in data.items():
    makh = str(value["Ma KH"])
    masv = str(value["Ma SV"])
    ho_va_ten_dem = str(value["Ho va ten dem"])
    ten_sv = str(value["Ten"])
    response = call_create_user_aum(makh, masv, ho_va_ten_dem, ten_sv)
    res_content = response.json()
    if 200 == response.status_code:
        if "name" in res_content and "accounts" in res_content:
            df.iloc[i, 13] = str(res_content["name"])
            df.iloc[i, 14] = str(res_content["accounts"]["account_number"])
        else:
            df.iloc[i, 13] = "conflict reference"
            df.iloc[i, 14] = "conflict reference"
    else:
        df.iloc[i, 13] = "Internal server error"
        df.iloc[i, 14] = "Internal server error"
    i += 1
df.to_excel(PATH_EXPORT_EXCEL, index=False)
