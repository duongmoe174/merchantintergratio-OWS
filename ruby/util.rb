# frozen_string_literal: true

require 'time'
require 'net/http'

class Util
  def self.send_http_request(uri:, headers:, payload: nil, http_method: 'GET')
    request_class = case http_method.upcase
                    when 'PUT' then Net::HTTP::Put
                    else
                      Net::HTTP::Get
                    end

    request = request_class.new(uri)
    builder_request_headers(request, headers)
    request.body = payload if payload

    begin
      response = Net::HTTP.start(uri.hostname, uri.port, use_ssl: true) { |http| http.request(request) }
      output_response(response)
    rescue => e
      puts "#{http_method.upcase}: request error: #{e.message}"
    end
  end

  def self.format_time_to_yyyymmdd(time)
    time.strftime('%Y%m%d')
  end

  def self.format_time_to_yyyymmddthhmmssz(time)
    time.utc.strftime('%Y%m%dT%H%M%SZ')
  end

  def self.parse_iso_string_to_date_object(date_string)
    Time.strptime(date_string, '%Y%m%dT%H%M%SZ')
  end

  def self.builder_request_headers(request, headers)
    headers.each { |header| request[header.split(': ').first] = header.split(': ', 2).last }
  end

  def self.output_response(response)
    puts "\nStatus: #{response.code} #{response.message}"
    puts "Response: #{response.body}"
    response.body
  end
end
