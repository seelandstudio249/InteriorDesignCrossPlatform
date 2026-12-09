using System.IO;
using UnityEngine;

public class DebugLogsCache : MonoBehaviour {
	private string logFilePath;

	private void Awake() {
		logFilePath = Path.Combine(Application.persistentDataPath, "Logs_File.txt");
		Application.logMessageReceived += HandleLog;
	}

	private void HandleLog(string logString, string stackTrace, LogType type) {
		string logEntry = $"[{System.DateTime.Now}] {type}:\nMessage: {logString}\n";

		if (!string.IsNullOrEmpty(stackTrace)) {
			logEntry += $"StackTrace:\n{stackTrace}\n";

			// Extract the line number and file from the stack trace if possible
			string[] stackLines = stackTrace.Split(new[] { '\n' }, System.StringSplitOptions.RemoveEmptyEntries);
			if (stackLines.Length > 0) {
				string firstRelevantLine = stackLines[0].Trim();
				logEntry += $"Possible Cause: {firstRelevantLine}\n";
			}
		}

		logEntry += "\n"; // Separate logs visually
		File.AppendAllText(logFilePath, logEntry);

		// Optional: Differentiate between log types
		//switch (type) {
		//	case LogType.Error:
		//	case LogType.Exception:
		//	Debug.LogError(logEntry); // Display in the Unity Console
		//	break;
		//	case LogType.Warning:
		//	Debug.LogWarning(logEntry);
		//	break;
		//	case LogType.Log:
		//	Debug.Log(logEntry);
		//	break;
		//}
	}

	void OnDestroy() {
		Application.logMessageReceived -= HandleLog;
	}
}
