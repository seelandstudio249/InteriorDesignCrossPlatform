using Paroxe.PdfRenderer;
using Paroxe.PdfRenderer.WebGL;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PDFReader : ManagerBaseScript {
	[Space(15)]
	[Header("PDF Panel")]
	[SerializeField] string pdfURL;
	private PDFDocument pdfDocument;
	private PDFJS_Promise<PDFDocument> documentPromise;
	int m_Page = 0;
	[SerializeField] ScrollRect scrollView;
	[SerializeField] GameObject pagePrefab;

	#region Object Pooling 
	private Queue<GameObject> pool = new Queue<GameObject>();

	public GameObject GetPage() {
		if (pool.Count > 0) {
			GameObject pooledPage = pool.Dequeue();
			pooledPage.SetActive(true);
			return pooledPage;
		} else {
			return Instantiate(pagePrefab, scrollView.content);
		}
	}

	public void ReturnPage() {
		pool.Clear();

		foreach (Transform child in scrollView.content) {
			GameObject pooledPage = child.gameObject;
			pooledPage.SetActive(false);
			pool.Enqueue(pooledPage);
		}
	}
	#endregion

	// Start is called before the first frame update
	void Start() {
		LoadPDFDocumentAsync(pdfURL);
	}

	// Update is called once per frame
	void Update() {
		if (documentPromise != null) {
			if (documentPromise.HasFinished) {
				if (documentPromise.HasSucceeded) {
					OnDocumentLoaded(documentPromise.Result);
				} else {
					OnDocumentLoadFailed();
				}
				documentPromise = null;
			}
		}
	}

	void LoadPDFDocumentAsync(string url) {
		documentPromise = PDFDocument.LoadDocumentFromUrlAsync(url);
	}

	void OnDocumentLoaded(PDFDocument document) {
		pdfDocument = document;
		int pageCount = pdfDocument.GetPageCount();
		for (int i = 0; i < pageCount; i++) {
			PDFRenderer renderer = new PDFRenderer();
			Texture2D tex = renderer.RenderPageToTexture(pdfDocument.GetPage(i), 1024, 1024);
			tex.filterMode = FilterMode.Bilinear;
			tex.anisoLevel = 8;
			Sprite pageSprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.zero);
			GameObject pageObj = GetPage();
			pageObj.GetComponent<Image>().sprite = pageSprite;
		}
	}

	void OnDocumentLoadFailed() {
		Debug.LogError("Failed to load PDF document.");
	}
}
