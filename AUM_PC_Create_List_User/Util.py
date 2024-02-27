from datetime import datetime
import requests


def formart_iso_time(time: datetime):
    return time.strftime("%Y%m%dT%H%M%SZ")


def formart_yyyymmdd_time(time: datetime):
    return time.strftime("%Y%m%d")


def parse_iso_string_to_date(iso_timestamp):
    parsed_datetime = datetime.strptime(iso_timestamp, "%Y%m%dT%H%M%SZ")
    return parsed_datetime


def get_bytes_utf_8(data):
    return data.encode("utf-8")


def call_put_request(url, content, header):
    response = requests.put(url, json=content, headers=header)
    print(response.status_code)
    print(response.text)
    return response


def call_post_request(url, content, header):
    response = requests.post(url, json=content, headers=header)
    print(response.status_code)
    print(response.text)


def call_get_request(url, header):
    response = requests.get(url, headers=header)
    print(response.status_code)
    print(response.text)


def sort_param(params: dict):
    params_sorted = dict(sorted(params.items(), key=lambda x: x[0]))
    return params_sorted
