# frozen_string_literal: true

require 'json'
require 'time'
require 'uri'
require_relative 'config'
require_relative 'util'

class FundTransfer
  def initialize(user_info:, amount:)
    @amount = amount
    @access_key_id = Config::PARTNER_PO
    @secret_access_key = Config::PARTNER_SECRET_KEY_PO
    @date = Time.now
    @iso_time = Util.format_time_to_yyyymmddthhmmssz(@date)
    @transfer_id = "FT_#{(Time.now.to_f * 1000).round}"
    @url_path = Config::URL_PREFIX_PO + "/accounts/#{Config::ACCOUNT_ID}/funds_transfers/#{@transfer_id}"
    @expires = 3600
    @payload = JSON.generate(paring_user_info(user_info))
  end

  def execute
    auth_string = generate_auth_string.sign
    request_url = URI.parse(Config::DOMAIN_PREFIX + url_path)

    puts auth_string
    puts "\n Request URL: #{request_url} \n"
    puts "\n Request Headers: #{request_headers(auth_string)} \n"

    Util.send_http_request(uri: request_url, headers: request_headers(auth_string), http_method: 'PUT', payload:)
  end


  private

  attr_reader :user_info, :payload, :amount, :access_key_id, :secret_access_key,
              :date, :iso_time, :transfer_id, :url_path, :expires


  def headers
    {
      'X-OP-Date' => iso_time,
      'X-OP-Expires' => expires
    }
  end

  def request_headers(auth_string)
    base = headers
    [
      "X-OP-Authorization: #{auth_string}",
      "X-OP-Date: #{base['X-OP-Date']}",
      "X-OP-Expires: #{base['X-OP-Expires']}",
      "Content-Length: #{payload.bytesize.to_s}"
    ]
  end

  def generate_auth_string
    Authorization.new(access_key_id:, secret_access_key:, http_method: 'PUT',
                      uri: url_path, headers:, payload:, timestamp: date, expires:)
  end

  def paring_user_info(response)
    {
      account_number: response['receipt_acc_id'],
      amount:,
      currency: response['currency'],
      funds_transfer_info: transfer_id,
      holder_name:  "TRAN THAI DUONG", #response['holder_name'],
      remark: 'TRAN THAI DUONG chuyen tien',
      swift_code: response['swift_code'],
    }
  end
end
