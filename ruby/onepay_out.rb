require 'time'
require 'cgi'
require_relative 'util'
require_relative 'authorization'
require_relative 'config'

class OnepayOut
  def initialize
    @access_key_id = Config::PARTNER_PO
    @secret_access_key = Config::PARTNER_SECRET_KEY_PO
    @account_id = Config::ACCOUNT_ID
    @date = Time.now
    @iso_time = Util.format_time_to_yyyymmddthhmmssz(@date)
    @microtime = Time.now.to_f
    @request_id = (@microtime * 1000).round.to_s
    @url_path = Config::URL_PREFIX_PO + '/customers'
    @expires = 3600
  end

  def po_get_account_info
    auth_string = generate_auth_string.sign
    request_url = URI.parse(Config::DOMAIN_PREFIX + url_path + query_string)

    puts auth_string
    puts "\n Request URL: #{request_url} \n"
    puts "\n Request Headers: #{request_headers(auth_string)} \n"

    Util.send_http_request(uri: request_url, headers: request_headers(auth_string))
  end

  private

  attr_reader :date, :iso_time, :microtime, :request_id, :url_path, :expires,
              :access_key_id, :secret_access_key, :account_id

  def query_string
    '?' + query_params.map { |k, v| "#{k}=#{CGI.escape(v.to_s)}" }.join('&')
  end

  def query_params
    {
      'request_id' => request_id,
      'swift_code' => 'ICBVVNVX',
      'amount' => '10000',
      'account_id' => account_id,
      'account_number' => '103000614434'
    }.sort.to_h
  end

  def headers
    {
      'Accept' => 'application/json',
      'Content-Type' => 'application/json',
      'X-OP-Date' => iso_time,
      'X-OP-Expires' => 3600
    }
  end

  def request_headers(auth_string)
    base = headers
    [
      "Accept: #{base['Accept']}",
      "Content-Type: #{base['Content-Type']}",
      "X-OP-Date: #{base['X-OP-Date']}",
      "X-OP-Authorization: #{auth_string}",
      "X-OP-Expires: #{base['X-OP-Expires']}"
    ]
  end

  def generate_auth_string
    Authorization.new(access_key_id:, secret_access_key:, uri: url_path,
      params: query_params, payload: "", headers:, timestamp: date, expires:)
  end
end
