using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public enum PanelType {
	TextAndImage,
	TextOnly,
	ImageOnly
}

[Serializable]
public class ItemDetails {
	public PanelType panelType;
	public string panelText;
	public Sprite panelImage;
}

public class PanelsManager : ManagerBaseScript {
	[SerializeField] ItemDetails[] itemContents;

	#region Control By Buttons
	[SerializeField] GameObject panelControlByButton;
	[SerializeField] TMP_Text panelControlByButtonContentText;
	[SerializeField] Image panelControlByButtonContentImage;
	[SerializeField] MRButtonClass nextButton, previousButton;
	int currentIndex = 0;
	#endregion

	#region Control By ScrollView
	[SerializeField] protected GameObject panelWithScrollView;
	public ScrollRect scrollRect;
	[SerializeField] protected Transform itemHolder;
	[SerializeField] protected GameObject textItemPrefab,textAndVideoItemPrefab, imageItemPrefab;
	#endregion

	protected override void Awake() {
		base.Awake();

		nextButton.button.OnClicked.AddListener(delegate {
			SwitchPanel(1);
		});

		previousButton.button.OnClicked.AddListener(delegate {
			SwitchPanel(-1);
		});
		DisplayContentButton();

		scrollRect.onValueChanged.AddListener(ScrollviewOnValueChange);

		DisplayContentScrollview();
	}

	#region Control By Buttons
	public void PageChanged(int newPageIndex) {
		currentIndex = newPageIndex;
	}

	void SwitchPanel(int direction) {
		if (itemContents.Length == 0) return;
		currentIndex += direction;
		if (currentIndex >= itemContents.Length) {
			currentIndex = itemContents.Length - 1;
		} else if (currentIndex < 0) {
			currentIndex = 0;
		}
		DisplayContentButton();
		((PanelsNetworking)networkingScript).SwitchPageServer(currentIndex);
	}

	public void DisplayContentButton() {
		UpdateButtonStates();
		panelControlByButtonContentText.text = itemContents[currentIndex].panelText;
		panelControlByButtonContentImage.sprite = itemContents[currentIndex].panelImage != null ? itemContents[currentIndex].panelImage : null;
		switch (itemContents[currentIndex].panelType) {
			case PanelType.TextAndImage:
			panelControlByButtonContentText.gameObject.SetActive(true);
			panelControlByButtonContentImage.gameObject.SetActive(true);
			break;
			case PanelType.TextOnly:
			panelControlByButtonContentText.gameObject.SetActive(true);
			panelControlByButtonContentImage.gameObject.SetActive(false);
			break;
			case PanelType.ImageOnly:
			panelControlByButtonContentText.gameObject.SetActive(false);
			panelControlByButtonContentImage.gameObject.SetActive(true);
			break;
		}
	}

	void UpdateButtonStates() {
		previousButton.button.gameObject.SetActive(currentIndex > 0);
		nextButton.button.gameObject.SetActive(currentIndex < itemContents.Length - 1);
	}
	#endregion

	#region Control By ScrollView
	void ResetScrollView() {
		scrollRect.verticalNormalizedPosition = 1f;
		scrollRect.horizontalNormalizedPosition = 0f;
	}

	void DisplayContentScrollview() {
		foreach(ItemDetails item in itemContents) {
			GameObject contentPrefab;
			PanelItem panelItem;
			switch (item.panelType) {
				case PanelType.TextAndImage:
				contentPrefab = Instantiate(textAndVideoItemPrefab, itemHolder);
				panelItem = contentPrefab.GetComponent<PanelItem>();
				panelItem.itemImage.sprite = item.panelImage;
				panelItem.itemText.text = item.panelText;
				break;
				case PanelType.TextOnly:
				contentPrefab = Instantiate(textItemPrefab, itemHolder);
				panelItem = contentPrefab.GetComponent<PanelItem>();
				panelItem.itemText.text = item.panelText;
				break;
				case PanelType.ImageOnly:
				contentPrefab = Instantiate(imageItemPrefab, itemHolder);
				panelItem = contentPrefab.GetComponent<PanelItem>();
				panelItem.itemImage.sprite = item.panelImage;
				break;
			}
		}
	}

	void ScrollviewOnValueChange(Vector2 scrollPos) {
		((PanelsNetworking)networkingScript).UpdateScrollPos(scrollPos.y);
	}

	public void ScrollPage(float targetPosition) {
		scrollRect.verticalNormalizedPosition = targetPosition;
	}
	#endregion
}
