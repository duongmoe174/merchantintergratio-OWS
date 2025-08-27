# frozen_string_literal: true

require 'digest'
require 'openssl'
require 'uri'
require 'cgi'
require_relative 'config'

class Authorization
  def initialize(access_key_id:, secret_access_key:, region: 'onepay', service: 'onepayout',
    http_method: 'GET', uri:, params: {}, headers:, payload:, timestamp:, expires:)
      @access_key_id = access_key_id
      @secret_access_key = secret_access_key
      @region = region
      @service = service
      @http_method = http_method
      @uri = uri
      @params = params
      @headers = headers
      @payload = payload
      @timestamp = timestamp
      @expires = expires
      @scope = "#{Util.format_time_to_yyyymmdd(timestamp)}/#{region}/#{service}/#{Config::TERMINATOR}"
  end

  def sign
    # Build the canonical request
    canonical_uri = uri_encode(uri)
    canonical_query_string = generate_query_string
    canonical_headers, signed_header_names = generate_header
    hashed_payload = sha256_hash(payload)
    canonical_request = generate_request(canonical_uri, canonical_query_string, canonical_headers,
                                         signed_header_names, hashed_payload)

    # Build string to sign
    string_to_sign = generate_signing_string(canonical_request)

    # Build Signature
    date_key = hmac_sha256("#{Config::SCHEME}#{@secret_access_key}", Util.format_time_to_yyyymmdd(@timestamp))
    date_region_key = hmac_sha256_hex(date_key, @region)
    date_region_service_key = hmac_sha256_hex(date_region_key, @service)
    signing_key = hmac_sha256_hex(date_region_service_key, Config::TERMINATOR)

    credential = "#{@access_key_id}/#{scope}"
    signature = hmac_sha256_hex(signing_key, string_to_sign)


    puts "\n#{canonical_request}"
    puts "\nstring_to_sign: #{string_to_sign}"
    puts "\ndate_key: #{date_key}"
    puts "\ndate_region_key: #{date_region_key}"
    puts "\ndate_region_service_key: #{date_region_service_key}"
    puts "\nsigning_key: #{signing_key}"
    puts "\nsignature: #{signature}"

    "#{Config::ALGORITHM} Credential=#{credential},SignedHeaders=#{signed_header_names},Signature=#{signature}"
  end

  private

  attr_reader :access_key_id, :secret_access_key, :region, :service, :http_method,
              :uri, :params, :headers, :payload, :timestamp, :expires, :scope

  def generate_header
    items = headers.map { |k, v| [k.to_s.downcase, v.to_s.strip] }
    canonical_headers = items.map { |k, v| "#{k}:#{v}" }.join("\n") + "\n"
    signed_header_names = items.map(&:first).join(";")

    [canonical_headers, signed_header_names]
  end

  def generate_request(canonical_uri, canonical_query_string, canonical_headers, signed_header_names, hashed_payload)
    "#{@http_method}\n#{canonical_uri}\n#{canonical_query_string}\n#{canonical_headers}\n#{signed_header_names}\n#{hashed_payload}"
  end

  def generate_query_string
    params.map do |key, value|
      "#{uri_encode(key.to_s, true)}=#{uri_encode(value.to_s, true)}"
    end.join('&')
  end

  def generate_signing_string(canonical_request)
    timestamp_str = Util.format_time_to_yyyymmddthhmmssz(@timestamp)
    "#{Config::ALGORITHM}\n#{timestamp_str}\n#{scope}\n#{sha256_hash(canonical_request)}"
  end

  def uri_encode(data, encode_slash = false)
    result = ""
    data.each_byte do |ch|
      if (ch >= 65 && ch <= 90) || # A-Z
        (ch >= 97 && ch <= 122) || # a-z
        (ch >= 48 && ch <= 57) ||  # 0-9
        ch == 95 || ch == 45 || ch == 126 || ch == 46 || # _ - ~ .
        (ch == 47 && !encode_slash) # /
        result += ch.chr
      else
        result += "%#{ch.to_s(16).upcase.rjust(2, '0')}"
      end
    end
    result
  end

  def sha256_hash(data)
    Digest::SHA256.hexdigest(data)
  end

  def hmac_sha256(key, data)
    OpenSSL::HMAC.hexdigest('sha256', key, data)
  end

  def hmac_sha256_hex(key, data)
    OpenSSL::HMAC.hexdigest('sha256', [key].pack('H*'), data)
  end
end
