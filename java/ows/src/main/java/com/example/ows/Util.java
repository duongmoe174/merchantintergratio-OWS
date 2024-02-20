package com.example.ows;

import java.io.BufferedReader;
import java.io.DataOutputStream;
import java.io.IOException;
import java.io.InputStreamReader;
import java.net.HttpURLConnection;
import java.net.URL;
import java.text.DateFormat;
import java.text.SimpleDateFormat;
import java.util.Date;
import java.util.Map;
import java.util.TimeZone;
import java.util.TreeMap;
import java.util.logging.Logger;

public class Util {

  private static final Logger logger = Logger.getLogger(Util.class.getName());

  private Util() {
  }

  public static synchronized String format(DateFormat dateFormat, Date date) {
    return dateFormat.format(date);
  }

  public static void executeGet(String targetURL, Map<String, Object> headerMap) throws IOException {
    try {
      // Create URL object
      URL url = new URL(targetURL);
      // Open a connection
      HttpURLConnection connection = (HttpURLConnection) url.openConnection();

      // Set the request method to GET
      connection.setRequestMethod("GET");

      // Set headers
      for (Map.Entry<String, Object> entry : headerMap.entrySet()) {
        String key = entry.getKey();
        String value = entry.getValue().toString();
        connection.setRequestProperty(key, value);
      }

      // Add any other headers as needed

      // Get the response code
      int responseCode = connection.getResponseCode();
      logger.info("Response Code: " + responseCode);

      // Read the response
      try (BufferedReader reader = new BufferedReader(new InputStreamReader(connection.getInputStream()))) {
        String line;
        StringBuilder response = new StringBuilder();
        while ((line = reader.readLine()) != null) {
          response.append(line);
        }
        logger.info("Response: " + response.toString());
      } catch (IOException e) {
        // Handle exceptions
        e.printStackTrace();
      } finally {
        // Close the connection
        connection.disconnect();
      }
    } catch (Exception e) {
      System.out.println(e);
    }
  }

  public static void executePut(String targetURL, Map<String, Object> headerMap,
      String content) {
    HttpURLConnection connection = null;
    try {
      // Create connection
      URL url = new URL(targetURL);
      connection = (HttpURLConnection) url.openConnection();
      connection.setRequestMethod("PUT");

      // Set Header
      for (Map.Entry<String, Object> entry : headerMap.entrySet()) {
        String key = entry.getKey();
        String value = entry.getValue().toString();
        connection.setRequestProperty(key, value);
      }

      connection.setDoOutput(true);
      // Send request
      DataOutputStream wr = new DataOutputStream(
          connection.getOutputStream());
      wr.writeBytes(content);
      wr.close();

      // Get Response
      BufferedReader in = new BufferedReader(
          new InputStreamReader(connection.getInputStream()));
      String inputLine;
      StringBuilder contentStr = new StringBuilder();
      while ((inputLine = in.readLine()) != null) {
        contentStr.append(inputLine);
      }
      in.close();
      logger.info(contentStr.toString());

    } catch (Exception e) {
      e.printStackTrace();
    } finally {
      if (connection != null) {
        connection.disconnect();
      }
    }
  }

  public static void executePost(String targetURL, Map<String, Object> headerMap,
      String content) {
    HttpURLConnection connection = null;
    try {
      // Create connection
      URL url = new URL(targetURL);
      connection = (HttpURLConnection) url.openConnection();
      connection.setRequestMethod("POST");

      // Set Header
      for (Map.Entry<String, Object> entry : headerMap.entrySet()) {
        String key = entry.getKey();
        String value = entry.getValue().toString();
        connection.setRequestProperty(key, value);
      }

      connection.setDoOutput(true);
      // Send request
      DataOutputStream wr = new DataOutputStream(
          connection.getOutputStream());
      wr.writeBytes(content);
      wr.close();

      // Get Response
      BufferedReader in = new BufferedReader(
          new InputStreamReader(connection.getInputStream()));
      String inputLine;
      StringBuilder contentStr = new StringBuilder();
      while ((inputLine = in.readLine()) != null) {
        contentStr.append(inputLine);
      }
      in.close();
      logger.info(contentStr.toString());

    } catch (Exception e) {
      e.printStackTrace();
    } finally {
      if (connection != null) {
        connection.disconnect();
      }
    }
  }

  public static Date parseIsoStringToDate(String isoString) {
    try {
      SimpleDateFormat simpleDateFormat = new SimpleDateFormat("yyyyMMdd'T'HHmmss'Z'");
      simpleDateFormat.setTimeZone(TimeZone.getTimeZone("UTC"));
      Date date = simpleDateFormat.parse(isoString);
      return date;
    } catch (Exception e) {
      System.out.println(e.getMessage());
      return null;
    }
  }

  public static TreeMap<String, Object> sortMap(Map<String, Object> queryParamMap) {
    return new TreeMap<>(queryParamMap);
  }
}
