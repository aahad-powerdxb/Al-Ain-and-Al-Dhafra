// ExploreData.cs

using UnityEngine;
using System.Collections.Generic;

// This class is for SIMPLE categories (like culture, wellness, etc.)
[System.Serializable]
public class ExploreDataContent
{
    public string category;
    public string title;
    public List<ButtonData> buttons; // A simple list of buttons
}

// NEW: This class is specifically for the HOTELS category
[System.Serializable]
public class HotelDataContent
{
    public string category;
    public string title;
    public List<HotelButtonSection> buttons; // A list of sections
}

// NEW: This class represents a single hotel section (e.g., "5 Star")
[System.Serializable]
public class HotelButtonSection
{
    public string hotelSection;
    public List<ButtonData> items; // The list of hotels in that section
}

// This ScriptableObject reference remains the same
[CreateAssetMenu(fileName = "New Explore Category", menuName = "Data/Explore Category")]
public class ExploreData : ScriptableObject
{
    public TextAsset jsonFile;
}

// This class for individual buttons remains the same
[System.Serializable]
public class ButtonData
{
    public string name;
    [TextArea(3, 10)]
    public string content;
    public string imageStr;
}