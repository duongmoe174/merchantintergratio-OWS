const axios = require("axios");
function jsonObjectToMap(jsonObject) {
  const resultMap = new Map();
  for (const key in jsonObject) {
    if (Object.hasOwnProperty.call(jsonObject, key)) {
      const element = jsonObject[key];
      resultMap.set(key, element);
    }
  }
  return resultMap;
}

function formatDateToYYYYMMDD(date) {
  const year = date.getUTCFullYear();
  const month = String(date.getUTCMonth() + 1).padStart(2, "0");
  const day = String(date.getUTCDate()).padStart(2, "0");

  return `${year}${month}${day}`;
}

function formatToISOString(date) {
  const year = date.getUTCFullYear();
  const month = String(date.getUTCMonth() + 1).padStart(2, "0");
  const day = String(date.getUTCDate()).padStart(2, "0");
  const hours = String(date.getUTCHours()).padStart(2, "0");
  const minutes = String(date.getUTCMinutes()).padStart(2, "0");
  const seconds = String(date.getUTCSeconds()).padStart(2, "0");

  return `${year}${month}${day}T${hours}${minutes}${seconds}Z`;
}

async function makeGetRequest(url, header) {
  console.log(url);
  const config = {
    method: "get",
    url: url,
    headers: header,
  };
  let res = await axios(config);
  console.log(res.status);
  console.log(res.data);
}

async function makePutRequest(url, data, header) {
  const config = {
    method: "put",
    url: url,
    data: data,
    headers: header,
  };
  let res = await axios(config);
  console.log(res.status);
  console.log(res.data);
}

async function makePostRequest(url, data, header) {
  const config = {
    method: "post",
    url: url,
    data: data,
    headers: header,
  };
  let res = await axios(config);
  console.log(res.status);
  console.log(res.data);
}

function parseDateString(inputDateString) {
  // Extract year, month, day, hour, minute, and second from the input string
  const year = inputDateString.slice(0, 4);
  const month = inputDateString.slice(4, 6);
  const day = inputDateString.slice(6, 8);
  const hour = inputDateString.slice(9, 11);
  const minute = inputDateString.slice(11, 13);
  const second = inputDateString.slice(13, 15);

  // Create the output date string in the desired format
  const outputDateString = `${year}-${month}-${day}T${hour}:${minute}:${second}Z`;
  const date = new Date(outputDateString);
  return date;
}

function sortObj(obj) {
  return Object.keys(obj)
    .sort()
    .reduce(function (result, key) {
      result[key] = obj[key];
      return result;
    }, {});
}

module.exports = {
  jsonObjectToMap,
  formatDateToYYYYMMDD,
  formatToISOString,
  makeGetRequest,
  makePutRequest,
  makePostRequest,
  parseDateString,
  sortObj,
};
