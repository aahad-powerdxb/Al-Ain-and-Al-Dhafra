using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using System.Linq;

public class NavigationManager : MonoBehaviour
{
    public static NavigationManager Instance;
    
    // --- NEW: The 3 Homepage Panels ---
    public GameObject grandHomePanel;
    public GameObject regionHomeAlAinPanel;
    public GameObject regionHomeAlDhafraPanel;
    
    public GameObject explorePanel;
    public GameObject showcasePanel;
    public GameObject oryxShowcasePanel;

    public List<Image> alAinButtonImages;
    public TextMeshProUGUI exploreTitleText;
    
    public GameObject sectionTitlePrefab;
    public GameObject sectionGridPrefab; 
    public GameObject contentContainer;   
    public GameObject exploreButtonPrefab;
    
    public TextMeshProUGUI showcaseTitleText;
    public TextMeshProUGUI showcaseContentText;
    public Image showcaseImage;

    private List<GameObject> _navigationHistory = new List<GameObject>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        SetupAlAinPanelImages();
        GoHome(); // Always start the app at the Grand Home
    }

    // --- NEW: Grand Home to Region Home Logic ---
    public void LoadRegionHome(string region)
    {
        if (region == "AlAin") ShowPanel(regionHomeAlAinPanel);
        else if (region == "AlDhafra") ShowPanel(regionHomeAlDhafraPanel);
        else Debug.LogError("Unknown region passed: " + region);
    }

    // --- UPDATED: Explore Screen Logic ---
    public void LoadExploreScreen(string categoryPath) // e.g., "AlAin/hotels"
    {
        // 1. Load the JSON dynamically based on the prefix passed from the button
        TextAsset jsonFile = Resources.Load<TextAsset>($"JSON/{categoryPath}");

        if (jsonFile == null)
        {
            Debug.LogError($"No JSON found at path: Resources/JSON/{categoryPath}");
            return;
        }

        // 2. Extract just the end word (e.g. "hotels") to check our logic branch
        string[] pathParts = categoryPath.Split('/');
        string categoryName = pathParts[pathParts.Length - 1]; 

        if (categoryName == "hotels")
        {
            HotelDataContent hotelData = JsonUtility.FromJson<HotelDataContent>(jsonFile.text);
            PopulateHotelPanel(hotelData, categoryPath);
        }
        else
        {
            ExploreDataContent exploreData = JsonUtility.FromJson<ExploreDataContent>(jsonFile.text);
            PopulateExplorePanel(exploreData, categoryPath);
        }

        ShowPanel(explorePanel);
    }

    // --- Back and Home Button Logic ---
    public void GoBack()
    {
        if (_navigationHistory.Count > 1)
        {
            GameObject currentPanel = _navigationHistory.Last();
            currentPanel.SetActive(false);

            _navigationHistory.RemoveAt(_navigationHistory.Count - 1);

            GameObject previousPanel = _navigationHistory.Last();
            previousPanel.SetActive(true);
        }
    }

    public void GoHome()
    {
        explorePanel.SetActive(false);
        showcasePanel.SetActive(false);
        oryxShowcasePanel.SetActive(false);
        regionHomeAlAinPanel.SetActive(false);
        regionHomeAlDhafraPanel.SetActive(false);

        grandHomePanel.SetActive(true);

        _navigationHistory.Clear();
        _navigationHistory.Add(grandHomePanel);
    }

    private void ShowPanel(GameObject panelToShow, bool addToHistory = true)
    {
        if (_navigationHistory.Count > 0)
        {
            _navigationHistory.Last().SetActive(false);
        }

        panelToShow.SetActive(true);

        var scrollRect = panelToShow.GetComponentInChildren<ScrollRect>();
        if (scrollRect != null) scrollRect.verticalNormalizedPosition = 1f;

        if (addToHistory)
        {
            _navigationHistory.Add(panelToShow);
        }
    }

    void SetupAlAinPanelImages()
    {
        foreach (Image contentImage in alAinButtonImages)
        {
            if (contentImage != null && contentImage.sprite != null)
            {
                AspectRatioFitter fitter = contentImage.GetComponent<AspectRatioFitter>();
                if (fitter != null) fitter.aspectRatio = contentImage.sprite.bounds.size.x / contentImage.sprite.bounds.size.y;
            }
        }
    }

    // Passed categoryPath down so buttons know where to look for images
    void PopulateExplorePanel(ExploreDataContent data, string categoryPath) 
    {
        exploreTitleText.text = data.title;
        foreach (Transform child in contentContainer.transform) Destroy(child.gameObject);

        if (sectionTitlePrefab != null)
        {
            GameObject titleInstance = Instantiate(sectionTitlePrefab, contentContainer.transform);
            var titleText = titleInstance.GetComponent<TextMeshProUGUI>();
            if (titleText != null) titleText.text = ""; 
        }

        GameObject gridInstance = Instantiate(sectionGridPrefab, contentContainer.transform);
        var gridContainer = gridInstance.transform.Find("GridContainer");
        var lastRowContainer = gridInstance.transform.Find("LastRowContainer");

        bool isOdd = data.buttons.Count % 2 != 0;
        int loopCount = isOdd ? data.buttons.Count - 1 : data.buttons.Count;

        for (int i = 0; i < loopCount; i++)
        {
            GameObject buttonInstance = Instantiate(exploreButtonPrefab, gridContainer);
            SetupButton(buttonInstance, data.buttons[i], categoryPath);
        }

        if (isOdd)
        {
            lastRowContainer.gameObject.SetActive(true);
            GameObject buttonInstance = Instantiate(exploreButtonPrefab, lastRowContainer);
            SetupButton(buttonInstance, data.buttons[data.buttons.Count - 1], categoryPath);
        }
        else lastRowContainer.gameObject.SetActive(false);
    }

    void PopulateHotelPanel(HotelDataContent data, string categoryPath)
    {
        exploreTitleText.text = data.title;
        foreach (Transform child in contentContainer.transform) Destroy(child.gameObject);

        foreach (HotelButtonSection section in data.buttons)
        {
            GameObject titleInstance = Instantiate(sectionTitlePrefab, contentContainer.transform);
            titleInstance.GetComponent<TextMeshProUGUI>().text = section.hotelSection;

            GameObject gridInstance = Instantiate(sectionGridPrefab, contentContainer.transform);
            var gridContainer = gridInstance.transform.Find("GridContainer");
            var lastRowContainer = gridInstance.transform.Find("LastRowContainer");

            bool isOdd = section.items.Count % 2 != 0;
            int loopCount = isOdd ? section.items.Count - 1 : section.items.Count;

            for (int i = 0; i < loopCount; i++)
            {
                GameObject buttonInstance = Instantiate(exploreButtonPrefab, gridContainer);
                SetupButton(buttonInstance, section.items[i], categoryPath);
            }

            if (isOdd)
            {
                lastRowContainer.gameObject.SetActive(true);
                GameObject buttonInstance = Instantiate(exploreButtonPrefab, lastRowContainer);
                SetupButton(buttonInstance, section.items[section.items.Count - 1], categoryPath);
            }
            else lastRowContainer.gameObject.SetActive(false);
        }
    }

    void SetupButton(GameObject buttonInstance, ButtonData buttonData, string categoryPath)
    {
        ButtonPrefab prefabScript = buttonInstance.GetComponent<ButtonPrefab>();
        if (prefabScript != null)
        {
            prefabScript.buttonLabel.text = buttonData.name;

            // This now evaluates perfectly to: "AlAin/hotels/image_name"
            string imagePath = $"{categoryPath}/{buttonData.imageStr}";
            Sprite buttonSprite = Resources.Load<Sprite>(imagePath);

            if (buttonSprite != null && prefabScript.photoContentImage != null)
            {
                prefabScript.photoContentImage.sprite = buttonSprite;
                AspectRatioFitter fitter = prefabScript.photoContentImage.GetComponent<AspectRatioFitter>();
                if (fitter != null) fitter.aspectRatio = buttonSprite.bounds.size.x / buttonSprite.bounds.size.y;
            }
            else
            {
                if (buttonSprite == null) Debug.LogWarning($"Button image not found at path: {imagePath}");
            }

            prefabScript.buttonComponent.onClick.AddListener(() => LoadShowcaseScreen(categoryPath, buttonData));
        }
    }

    public void LoadShowcaseScreen(string categoryPath, ButtonData buttonData)
    {
        PopulateShowcasePanel(categoryPath, buttonData);
        ShowPanel(showcasePanel);
    }

    void PopulateShowcasePanel(string categoryPath, ButtonData data)
    {
        showcaseTitleText.text = data.name;
        showcaseContentText.text = data.content;

        string imagePath = $"{categoryPath}/{data.imageStr}";
        Sprite showcaseSprite = Resources.Load<Sprite>(imagePath);

        if (showcaseSprite != null)
        {
            showcaseImage.sprite = showcaseSprite;
            showcaseImage.enabled = true;

            AspectRatioFitter fitter = showcaseImage.GetComponent<AspectRatioFitter>();
            if (fitter != null) fitter.aspectRatio = showcaseSprite.bounds.size.x / showcaseSprite.bounds.size.y;
        }
        else
        {
            showcaseImage.enabled = false;
            Debug.LogWarning($"Showcase image not found at path: {imagePath}");
        }
    }

    public void LoadOryxShowcaseScreen()
    {
        ShowPanel(oryxShowcasePanel);
    }
}