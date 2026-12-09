using Assets.Scripts;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PhotoManagerGraphicBlitMethod : ManagerBaseScript {
	[SerializeField] RawImage photoImage;
	[SerializeField] MRButtonClass takePhotoButton;

	[SerializeField] Material ShaderForScaling;
	RenderTexture intermediateRenderTexture;
	WebCamTexture webCamTexture;
	Texture2D tex;
	private static WebCamTextureAccess WebCamTextureAccess => WebCamTextureAccess.Instance;

	protected override void Awake() {
		base.Awake();
		webCamTexture = new WebCamTexture(WebCamTextureAccess.requestedCameraResolution.x, WebCamTextureAccess.requestedCameraResolution.y, 4);
		webCamTexture.Play();
		intermediateRenderTexture = new RenderTexture(Parameters.ModelImageResolution.x, Parameters.ModelImageResolution.y, 24);
		tex = new Texture2D(intermediateRenderTexture.width, intermediateRenderTexture.height, TextureFormat.RGB24, false);
		ShaderForScaling.SetFloat("_Aspect", 1);

		takePhotoButton.button.OnClicked.AddListener(delegate {
			TakePhoto();
		});
	}

	// Start is called before the first frame update
	void Start() {

	}

	// Update is called once per frame
	void Update() {

	}

	void TakePhoto() {
		Graphics.Blit(webCamTexture, this.intermediateRenderTexture, this.ShaderForScaling);
		RenderTexture currentTexture = intermediateRenderTexture;
		RenderTexture.active = currentTexture;
		Texture2D snapshotTexture = new Texture2D(currentTexture.width, currentTexture.height, TextureFormat.RGB24, false);
		snapshotTexture.ReadPixels(new Rect(0, 0, currentTexture.width, currentTexture.height), 0, 0);
		snapshotTexture.Apply();
		RenderTexture.active = null;
		photoImage.texture = snapshotTexture;
	}
}
