using UnityEngine;
using System.Collections;
using TMPro;
using System.Net.Http;
using System.Threading.Tasks;
using System;
using UnityEngine.Networking;
using MixedReality.Toolkit.UX;
using System.Collections.Generic;
using System.Text;
using System.IO;

public class ApiManager : ManagerBaseScript {
    public static string token = "36|uzg9O82lpY2mQB1u9B9S1WNMUCRTA3noVdJqQZfD";
    [SerializeField] string baseUrl = "https://api.lyrics.ovh/";

    public static WWWForm form;

    [SerializeField] MRTKTMPInputField artistName, songName;
    [SerializeField] TMP_Text lyrics;
    [SerializeField] MRButtonClass getLyricsButton;


    protected override void Awake() {
        base.Awake();
        getLyricsButton.button.OnClicked.AddListener(delegate {
			//StartCoroutine(GetDataFromAPI());
			string APIMiddlePath = $"v1/{artistName.text}/{songName.text}"; // Construct API path

			Dictionary<string, string> queryParams = new Dictionary<string, string>(); // No extra query params needed

			APICallGETWithParameters(APIMiddlePath, queryParams, () => { }, OnLyricsDownloadHandler);
		});
    }

	private void OnLyricsDownloadHandler(DownloadHandler handler) {
		string jsonResponse = handler.text;
		Debug.Log("Response: " + jsonResponse);
		lyrics.text = jsonResponse; // Display lyrics in UI
	}

	private string BuildUrlWithParams(string baseUrl, Dictionary<string, string> queryParams) {
		StringBuilder url = new StringBuilder(baseUrl);
		if (queryParams != null && queryParams.Count > 0) {
			url.Append("?");
			foreach (var param in queryParams) {
				url.AppendFormat("{0}={1}&", param.Key, UnityWebRequest.EscapeURL(param.Value, Encoding.UTF8).Replace("+", "%20"));
			}
			url.Length--; // Remove the trailing "&"
		}

		return url.ToString();
	}

	#region POST API
	public void APICallPOSTWithParameters(string APIPostMiddlePath, Dictionary<string, string> qParams = null, Action callBackNormal = null, Action<DownloadHandler> callbackDH = null) {
		string urlCombine = $"{baseUrl.TrimEnd('/')}/{APIPostMiddlePath.TrimStart('/')}";
		string url = BuildUrlWithParams(urlCombine, qParams);
		StartCoroutine(APICallPOSTWithParam(url, APIPostMiddlePath, callBackNormal, callbackDH));
	}

	private IEnumerator APICallPOSTWithParam(string url, string APIPostMiddlePath, Action callBackNormal = null, Action<DownloadHandler> callbackDH = null) {
		//Debug.Log($"Post Request From: {APIPostMiddlePath}");
		UnityWebRequest request = new UnityWebRequest(url, "POST");
		request.downloadHandler = new DownloadHandlerBuffer();
		request.SetRequestHeader("Content-Type", "application/json");

		yield return request.SendWebRequest();

		// Check for network errors
		if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError) {
			Debug.LogError($"Connection Error or Protocol, \nError Post Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIPostMiddlePath}");
		} else {
			// Parse the response JSON if the status code is 200
			if (request.responseCode >= 200 && request.responseCode < 300) {
				//Debug.Log("POST Request successful: " + request.downloadHandler.text);
				if (callBackNormal != null) {
					callBackNormal.Invoke();
				}
				if (callbackDH != null) {
					callbackDH.Invoke(request.downloadHandler);
				}
			} else {
				Debug.LogError($"POST Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIPostMiddlePath}");
			}
		}
	}

	public IEnumerator APICallPOST(string APIPostMiddlePath, string jsonData, Action callBackNormal = null, Action<DownloadHandler> callbackDH = null) {
		//Debug.Log($"Post Request From: {APIPostMiddlePath}");
		UnityWebRequest request = new UnityWebRequest(Path.Combine(baseUrl, APIPostMiddlePath), "POST");
		byte[] jsonToSend = Encoding.UTF8.GetBytes(jsonData);
		request.uploadHandler = new UploadHandlerRaw(jsonToSend);
		request.downloadHandler = new DownloadHandlerBuffer();
		request.SetRequestHeader("Content-Type", "application/json");

		yield return request.SendWebRequest();

		// Check for network errors
		if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError) {
			Debug.LogError($"Connection Error or Protocol, \nError Post Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIPostMiddlePath}");
			Debug.LogError($"This is the data {jsonData}");
		} else {
			// Parse the response JSON if the status code is 200
			if (request.responseCode >= 200 && request.responseCode < 300) {
				//Debug.Log("Post successful: " + request.downloadHandler.text);
				if (callBackNormal != null) {
					callBackNormal.Invoke();
				}
				if (callbackDH != null) {
					callbackDH.Invoke(request.downloadHandler);
				}
			} else {
				Debug.LogError($"POST Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIPostMiddlePath}");
				Debug.LogError($"This is the data {jsonData}");
			}
		}
	}

	public IEnumerator APICallPOSTWithoutLoadingPanel(string APIPostMiddlePath, string jsonData, Action callBackNormal = null, Action<DownloadHandler> callbackDH = null) {
		//Debug.Log($"Post Request Without Loading Panel From: {APIPostMiddlePath}");

		UnityWebRequest request = new UnityWebRequest(Path.Combine(baseUrl, APIPostMiddlePath), "POST");
		byte[] jsonToSend = Encoding.UTF8.GetBytes(jsonData);
		request.uploadHandler = new UploadHandlerRaw(jsonToSend);
		request.downloadHandler = new DownloadHandlerBuffer();
		request.SetRequestHeader("Content-Type", "application/json");

		yield return request.SendWebRequest();

		//Debug.Log("Success sending SignalR data to EY API");

		if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError) {
			Debug.LogError($"Connection Error or Protocol, \nError Post Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIPostMiddlePath}");
			Debug.LogError($"This is the data {jsonData}");
		} else {
			if (request.responseCode >= 200 && request.responseCode < 300) {
				//Debug.Log("Code" + request.responseCode);
				//Debug.Log("Post successful: " + request.downloadHandler.text);
				if (callBackNormal != null) {
					callBackNormal.Invoke();
				}
				if (callbackDH != null) {
					callbackDH.Invoke(request.downloadHandler);
				}
			} else {
				Debug.LogError($"POST Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIPostMiddlePath}");
				Debug.LogError($"This is the data {jsonData}");
			}
		}
	}
	#endregion

	#region GET API
	public void APICallGETWithParameters(string APIGetMiddlePath, Dictionary<string, string> qParams = null, Action callBackNormal = null, Action<DownloadHandler> callbackDH = null) {
		string urlCombine = $"{baseUrl.TrimEnd('/')}/{APIGetMiddlePath.TrimStart('/')}";
		string url = BuildUrlWithParams(urlCombine, qParams);
		StartCoroutine(APICallGETUrl(url, APIGetMiddlePath, callBackNormal, callbackDH));
	}


	private IEnumerator APICallGETUrl(string url, string APIGetMiddlePath, Action callBackNormal = null, Action<DownloadHandler> callbackDH = null) {
		//Debug.Log($"Get Request From: {APIGetMiddlePath}");
		UnityWebRequest request = new UnityWebRequest(url, "GET");
		request.downloadHandler = new DownloadHandlerBuffer();
		request.SetRequestHeader("Content-Type", "application/json");

		yield return request.SendWebRequest();

		if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError) {
			Debug.LogError($"Connection Error or Protocol, \nError GET Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIGetMiddlePath}");
		} else {
			// Parse the response JSON if the status code is 200
			if (request.responseCode >= 200 && request.responseCode < 300) {
				//Debug.Log("GET Request successful: " + request.downloadHandler.text);
				if (callBackNormal != null) {
					callBackNormal.Invoke();
				}
				if (callbackDH != null) {
					callbackDH.Invoke(request.downloadHandler);
				}
			} else {
				Debug.LogError($"GET Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIGetMiddlePath}");
			}
		}
	}

	public IEnumerator APICallGET(string APIGetMiddlePath, string jsonData, Action callBackNormal = null, Action<DownloadHandler> callbackDH = null) {
		//Debug.Log($"Get Request From: {APIGetMiddlePath}");
		UnityWebRequest request = new UnityWebRequest(Path.Combine(baseUrl, APIGetMiddlePath), "GET");
		byte[] jsonToSend = Encoding.UTF8.GetBytes(jsonData);
		request.uploadHandler = new UploadHandlerRaw(jsonToSend);
		request.downloadHandler = new DownloadHandlerBuffer();
		request.SetRequestHeader("Content-Type", "application/json");

		yield return request.SendWebRequest();

		// Check for network errors
		if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError) {
			Debug.LogError($"Connection Error or Protocol, \nError GET Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIGetMiddlePath}");
		} else {
			// Parse the response JSON if the status code is 200
			if (request.responseCode >= 200 && request.responseCode < 300) {
				//Debug.Log("GET successful: " + request.downloadHandler.text);
				if (callBackNormal != null) {
					callBackNormal.Invoke();
				}
				if (callbackDH != null) {
					callbackDH.Invoke(request.downloadHandler);
				}
			} else {
				Debug.LogError($"GET Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIGetMiddlePath}");
			}
		}
	}
	#endregion

	#region PUT API
	public void APICallPUTWithParameters(string APIGetMiddlePath, Dictionary<string, string> qParams = null, Action callBackNormal = null, Action<DownloadHandler> callbackDH = null) {
		string urlCombine = $"{baseUrl.TrimEnd('/')}/{APIGetMiddlePath.TrimStart('/')}";
		string url = BuildUrlWithParams(urlCombine, qParams);
		StartCoroutine(APICallPUT(url, APIGetMiddlePath, callBackNormal, callbackDH));
	}


	private IEnumerator APICallPUT(string url, string APIPutMiddlePath, Action callBackNormal = null, Action<DownloadHandler> callbackDH = null) {
		//Debug.Log($"Calling Put API From {APIPutMiddlePath}");
		UnityWebRequest request = new UnityWebRequest(url, "PUT");
		request.downloadHandler = new DownloadHandlerBuffer();
		request.SetRequestHeader("Content-Type", "application/json");

		yield return request.SendWebRequest();

		// Check for network errors
		if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError) {
			Debug.LogError($"Connection Error or Protocol, \nError PUT Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIPutMiddlePath}");
		} else {
			// Parse the response JSON if the status code is 200
			if (request.responseCode >= 200 && request.responseCode < 300) {
				//Debug.Log("GET Request successful: " + request.downloadHandler.text);
				if (callBackNormal != null) {
					callBackNormal.Invoke();
				}
				if (callbackDH != null) {
					callbackDH.Invoke(request.downloadHandler);
				}
			} else {
				Debug.LogError($"PUT Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIPutMiddlePath}");
			}
		}
	}

	public IEnumerator APICallPut(string APIPutMiddlePath, string jsonData, Action callBackNormal = null, Action<DownloadHandler> callbackDH = null) {
		//Debug.Log($"Calling Put API From {APIPutMiddlePath}");
		yield return new WaitForSeconds(1);
		UnityWebRequest request = new UnityWebRequest(Path.Combine(baseUrl, APIPutMiddlePath), "PUT");
		if (!string.IsNullOrEmpty(jsonData)) {
			byte[] jsonToSend = Encoding.UTF8.GetBytes(jsonData);
			request.uploadHandler = new UploadHandlerRaw(jsonToSend);
			request.SetRequestHeader("Content-Type", "application/json");
		}
		request.downloadHandler = new DownloadHandlerBuffer();

		yield return request.SendWebRequest();

		// Check for network errors
		if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError) {
			Debug.LogError($"Connection Error or Protocol, \nError PUT Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIPutMiddlePath}");
			Debug.LogError($"This is the data {jsonData}");
			yield return null;
		} else {
			// Parse the response JSON if the status code is 200
			if (request.responseCode >= 200 && request.responseCode < 300) {
				//Debug.Log("PUT successful: " + request.downloadHandler.text);
				if (callBackNormal != null) {
					callBackNormal.Invoke();
				}
				if (callbackDH != null) {
					callbackDH.Invoke(request.downloadHandler);
				}
			} else {
				Debug.LogError($"PUT Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIPutMiddlePath}");
				Debug.LogError($"This is the data {jsonData}");
			}
		}
	}
	#endregion

	#region DELETE API
	public void APICallDELETEWithParameters(string APIDeleteMiddlePath, Dictionary<string, string> qParams = null, Action callBackNormal = null, Action<DownloadHandler> callbackDH = null) {
		string urlCombine = $"{baseUrl.TrimEnd('/')}/{APIDeleteMiddlePath.TrimStart('/')}";
		string url = BuildUrlWithParams(urlCombine, qParams);
		StartCoroutine(APICallGET(url, APIDeleteMiddlePath, callBackNormal, callbackDH));
	}

	private IEnumerator APICallDELETE(string url, string APIDeleteMiddlePath, Action callBackNormal = null, Action<DownloadHandler> callbackDH = null) {
		//Debug.Log($"Calling Delete API From {APIDeleteMiddlePath}");
		UnityWebRequest request = new UnityWebRequest(url, "DELETE");
		request.downloadHandler = new DownloadHandlerBuffer();
		request.SetRequestHeader("Content-Type", "application/json");

		yield return request.SendWebRequest();

		// Check for network errors
		if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError) {
			Debug.LogError($"Connection Error or Protocol, \nError DELETE Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIDeleteMiddlePath}");
		} else {
			// Parse the response JSON if the status code is 200
			if (request.responseCode >= 200 && request.responseCode < 300) {
				//Debug.Log("DELETE Request successful: " + request.downloadHandler.text);
				if (callBackNormal != null) {
					callBackNormal.Invoke();
				}
				if (callbackDH != null) {
					callbackDH.Invoke(request.downloadHandler);
				}
			} else {
				Debug.LogError($"DELETE Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIDeleteMiddlePath}");
			}
		}
	}

	public IEnumerator APICallDelete(string APIDeleteMiddlePath, Action callBackNormal = null, Action<DownloadHandler> callbackDH = null) {
		//Debug.Log($"Calling Delete API From {APIDeleteMiddlePath}");
		yield return new WaitForSeconds(1);
		// Use "DELETE" method with the UnityWebRequest
		UnityWebRequest request = new UnityWebRequest($"{baseUrl.TrimEnd('/')}/{APIDeleteMiddlePath.TrimStart('/')}", "DELETE");
		request.downloadHandler = new DownloadHandlerBuffer();
		request.SetRequestHeader("Content-Type", "application/json");

		yield return request.SendWebRequest();

		// Check for network errors
		if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError) {
			Debug.LogError($"Connection Error or Protocol, \nError DELETE Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIDeleteMiddlePath}");
			yield return null;
		} else {
			// Parse the response if the status code indicates success (200 or 204)
			if (request.responseCode >= 200 && request.responseCode < 300) {
				//Debug.Log("DELETE successful: " + request.downloadHandler.text);
				if (callBackNormal != null) {
					callBackNormal.Invoke();
				}
				if (callbackDH != null) {
					callbackDH.Invoke(request.downloadHandler);
				}
			} else {
				// Handle other status codes if necessary
				Debug.LogError($"DELETE Request Error - Code: {request.responseCode}\nError: {request.error}\nMiddle Path: {APIDeleteMiddlePath}");
			}
		}
	}
	#endregion
}
