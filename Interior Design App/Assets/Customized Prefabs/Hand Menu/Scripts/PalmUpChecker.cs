using MixedReality.Toolkit;
using MixedReality.Toolkit.Input;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PalmUpChecker : MonoBehaviour {
	public float facingCameraTrackingThreshold = 80.0f;
	public bool requireFlatHand = false;

	private ControllerLookup controllerLookup;
	public ControllerLookup ControllerLookup => controllerLookup;
	public ArticulatedHandController LeftHand => (ArticulatedHandController)controllerLookup.LeftHandController;
	public ArticulatedHandController RightHand => (ArticulatedHandController)controllerLookup.RightHandController;
	public bool leftHandUp, rightHandUp;
	public bool leftHandWaving, rightHandWaving;

	private Dictionary<ArticulatedHandController, Queue<Vector3>> handPositionHistory = new Dictionary<ArticulatedHandController, Queue<Vector3>>();
	public int positionHistorySize = 10;
	public float waveThresholdDistance = 0.05f;

	public bool leftHandPinching, rightHandPinching;

	private void Awake() {
		if (controllerLookup == null) {
			ControllerLookup[] lookups = GameObject.FindObjectsOfType(typeof(ControllerLookup)) as ControllerLookup[];
			if (lookups.Length == 0) {
				Debug.LogError(
					"Could not locate an instance of the ControllerLookup class in the hierarchy. It is recommended to add ControllerLookup to your camera rig.");
			} else if (lookups.Length > 1) {
				Debug.LogWarning(
					"Found more than one instance of the ControllerLookup class in the hierarchy. Defaulting to the first instance.");
				controllerLookup = lookups[0];
			} else {
				controllerLookup = lookups[0];
			}
		}

		handPositionHistory[LeftHand] = new Queue<Vector3>();
		handPositionHistory[RightHand] = new Queue<Vector3>();
	}

	void Update() {
		leftHandUp = CheckPalmOrientation(LeftHand);
		rightHandUp = CheckPalmOrientation(RightHand);

		//if (leftHandUp) {
		leftHandWaving = DetectWaveGesture(LeftHand, out string leftWaveDirection);
		//if (leftHandWaving) {
		//	Debug.Log($"Left hand is waving toward {leftWaveDirection}.");
		//}
		//}

		//if (rightHandUp) {
		rightHandWaving = DetectWaveGesture(RightHand, out string rightWaveDirection);
		//if (rightHandWaving) {
		//	Debug.Log($"Right hand is waving toward {rightWaveDirection}.");
		//}
		//}

		leftHandPinching = DetectPinch(LeftHand, out float leftPinchStrength);
		//if (leftHandPinching) {
		//	Debug.Log($"Left hand is pinching with strength {leftPinchStrength}.");
		//}

		rightHandPinching = DetectPinch(RightHand, out float rightPinchStrength);
		//if (rightHandPinching) {
		//	Debug.Log($"Right hand is pinching with strength {rightPinchStrength}.");
		//}
	}

	private bool CheckPalmOrientation(ArticulatedHandController hand) {
		if (XRSubsystemHelpers.HandsAggregator != null &&
			XRSubsystemHelpers.HandsAggregator.TryGetJoint(TrackedHandJoint.Palm, hand.HandNode, out HandJointPose palmPose)) {
			// Calculate dot product between palm up vector and camera forward vector
			float dotProduct = Vector3.Dot(palmPose.Up, Camera.main.transform.forward);

			// Calculate the angle in degrees
			float palmCameraAngle = Mathf.Acos(dotProduct) * Mathf.Rad2Deg;

			// Check if the palm is facing up (towards the camera)
			if (palmCameraAngle < facingCameraTrackingThreshold) {
				if (IsPalmMeetingThresholdRequirements(hand, palmPose, palmCameraAngle)) {
					Debug.Log($"{hand} hand's palm is facing up.");
					return true;
				}
			}
		}
		return false;
	}

	private bool IsPalmMeetingThresholdRequirements(ArticulatedHandController hand, HandJointPose palmPose, float palmCameraAngle) {
		if (requireFlatHand) {
			// Example flat hand requirement check: Adjust to your specific criteria
			if (XRSubsystemHelpers.HandsAggregator.TryGetJoint(TrackedHandJoint.IndexTip, hand.HandNode, out HandJointPose indexTipPose) &&
				XRSubsystemHelpers.HandsAggregator.TryGetJoint(TrackedHandJoint.RingTip, hand.HandNode, out HandJointPose ringTipPose)) {
				Vector3 indexToPalm = palmPose.Position - indexTipPose.Position;
				Vector3 ringToPalm = palmPose.Position - ringTipPose.Position;
				float indexRingAngle = Vector3.Angle(indexToPalm, ringToPalm);
				return indexRingAngle > 150.0f;
			}
			return false;
		}

		return true;
	}

	private bool DetectWaveGesture(ArticulatedHandController hand, out string waveDirection) {
		waveDirection = string.Empty;

		if (XRSubsystemHelpers.HandsAggregator != null &&
			XRSubsystemHelpers.HandsAggregator.TryGetJoint(TrackedHandJoint.Palm, hand.HandNode, out HandJointPose palmPose)) {
			// Update the position history
			var history = handPositionHistory[hand];
			history.Enqueue(palmPose.Position);

			if (history.Count > positionHistorySize) {
				history.Dequeue();
			}

			// Check for side-to-side movement
			if (history.Count >= positionHistorySize) {
				Vector3[] positions = history.ToArray();
				float totalMovement = 0.0f;
				float horizontalDirection = 0.0f;

				for (int i = 1; i < positions.Length; i++) {
					float horizontalDelta = positions[i].x - positions[i - 1].x;
					totalMovement += Mathf.Abs(horizontalDelta);
					horizontalDirection += horizontalDelta; // Accumulate directional movement
				}

				// If movement exceeds the threshold, consider it a wave
				if (totalMovement > waveThresholdDistance) {
					waveDirection = horizontalDirection > 0 ? "Right" : "Left";
					Debug.Log($"{hand} hand is waving toward {waveDirection}.");
					return true;
				}
			}
		}

		return false;
	}

	private bool DetectPinch(ArticulatedHandController hand, out float pinchStrength) {
		pinchStrength = 0.0f;

		if (XRSubsystemHelpers.HandsAggregator != null) {
			// Get index tip and thumb tip joint positions
			if (XRSubsystemHelpers.HandsAggregator.TryGetJoint(TrackedHandJoint.IndexTip, hand.HandNode, out HandJointPose indexTipPose) &&
				XRSubsystemHelpers.HandsAggregator.TryGetJoint(TrackedHandJoint.ThumbTip, hand.HandNode, out HandJointPose thumbTipPose)) {
				// Calculate the distance between the index tip and thumb tip
				float distance = Vector3.Distance(indexTipPose.Position, thumbTipPose.Position);

				// Define a threshold for pinch detection
				float pinchThreshold = 0.02f; // Adjust as needed (in meters)

				pinchStrength = Mathf.Clamp01(1.0f - (distance / pinchThreshold));

				// A pinch is detected if the pinch strength is above a certain value
				return pinchStrength > 0.5f;
			}
		}

		return false;
	}
}
