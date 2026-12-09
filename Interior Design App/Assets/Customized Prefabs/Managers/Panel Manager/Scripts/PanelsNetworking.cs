using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;

public class PanelsNetworking : ManagerNetworkingBaseScript {
	protected override void Awake() {
		base.Awake();
		newScrollPos.OnChange += scrollPosChange;
	}

	[ServerRpc(RequireOwnership = false)]
	public void SwitchPageServer(int newPageIndex) {
		SwitchPageObserver(newPageIndex);
	}

	[ObserversRpc(BufferLast = true)]
	void SwitchPageObserver(int newPageIndex) {
		PanelsManager manager = (PanelsManager)managerScript;
		manager.PageChanged(newPageIndex);
		manager.DisplayContentButton();
	}

	readonly SyncVar<float> newScrollPos = new SyncVar<float>(new SyncTypeSettings(0.5f));
	[ServerRpc(RequireOwnership = false)] public void UpdateScrollPos(float newPos) => newScrollPos.Value = newPos;

	void scrollPosChange(float prev, float next, bool asServer) {
		PanelsManager manager = (PanelsManager)managerScript;
		manager.ScrollPage(next);
	}
}
