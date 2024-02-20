package main

import (
	"bytes"
	"fmt"
	"io/ioutil"
	"net/http"
	"sort"
	"time"
)

const (
	YYYYMMDD             = "20060102"
	yyyy_MM_ddTHH_mm_ssZ = "20060102T150405Z"
)

type MapSort struct {
	Key   string
	Value string
}

func FormatTimeToYYYYMMDDTHHMMSSZ(inputTime time.Time) string {
	return inputTime.UTC().Format(yyyy_MM_ddTHH_mm_ssZ)
}

func FormatTimeToYYYYMMDD(inputTime time.Time) string {
	return inputTime.UTC().Format(YYYYMMDD)
}

func ParseIsoStringToDateObject(dateString string) time.Time {
	layout := "20060102T150405Z"

	// Parse the date string into a time.Time object
	parsedTime, err := time.Parse(layout, dateString)
	if err != nil {
		fmt.Println("Error:", err)
	}

	return parsedTime
}

func CallPutRequest(url string, content string, headers map[string]string) {
	fmt.Println("url: ", url)
	payload := []byte(content)
	request, err := http.NewRequest("PUT", url, bytes.NewBuffer(payload))
	if err != nil {
		fmt.Println("Error creating request:", err)
		return
	}

	for key, value := range headers {
		request.Header.Set(key, value)
	}

	client := &http.Client{}

	response, err := client.Do(request)
	if err != nil {
		fmt.Println("Error sending request:", err)
		return
	}

	defer response.Body.Close()

	fmt.Println("Response Status:", response.Status)
	body, err := ioutil.ReadAll(response.Body)
	if err != nil {
		fmt.Println("error read response:", err)
		return
	}
	fmt.Println(string(body))
}

func CallPostRequest(url string, content string, headers map[string]string) {
	fmt.Println("url: ", url)
	payload := []byte(content)
	request, err := http.NewRequest("POST", url, bytes.NewBuffer(payload))
	if err != nil {
		fmt.Println("Error creating request:", err)
		return
	}

	for key, value := range headers {
		request.Header.Set(key, value)
	}

	client := &http.Client{}

	response, err := client.Do(request)
	if err != nil {
		fmt.Println("Error sending request:", err)
		return
	}

	defer response.Body.Close()

	fmt.Println("Response Status:", response.Status)
	body, err := ioutil.ReadAll(response.Body)
	if err != nil {
		fmt.Println("error read response:", err)
		return
	}
	fmt.Println(string(body))
}

func CallGetRequest(url string, headers map[string]string) {
	fmt.Println("url: ", url)
	request, err := http.NewRequest("GET", url, nil)
	if err != nil {
		fmt.Println("Error creating request:", err)
		return
	}

	for key, value := range headers {
		request.Header.Set(key, value)
	}

	client := &http.Client{}

	response, err := client.Do(request)
	if err != nil {
		fmt.Println("Error sending request:", err)
		return
	}

	defer response.Body.Close()

	fmt.Println("Response Status:", response.Status)
	body, err := ioutil.ReadAll(response.Body)
	if err != nil {
		fmt.Println("error read response", err)
		return
	}
	fmt.Println(string(body))
}

func sortParams(paramMap map[string]string) []MapSort {
	keys := make([]string, 0, len(paramMap))
	for k := range paramMap {
		keys = append(keys, k)
	}
	sort.Strings(keys)
	mapSorted := []MapSort{}

	//var paramMapSorted map[string]string
	for _, k := range keys {
		value := paramMap[k]
		for n := range paramMap {
			if k == n {
				mapSorted = append(mapSorted, MapSort{Key: k, Value: value})
			}
		}
	}
	return mapSorted
}
