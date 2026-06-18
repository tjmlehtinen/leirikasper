using UnityEngine;

public class SaveManager : MonoBehaviour
{

    public PartSelector hair;
    public PartSelector eyes;
    public PartSelector mouth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadCharacter();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SavePart(PartSelector part, string id)
    {
        PlayerPrefs.SetInt(id + "part", part.GetIndex());
    }

    void LoadPart(PartSelector part, string id)
    {
        int i = PlayerPrefs.GetInt(id + "part");
        part.SetIndex(i);
    }

    public void SaveCharacter()
    {
        SavePart(hair, "hair");
        SavePart(eyes, "eyes");
        SavePart(mouth, "mouth");
    }

    public void LoadCharacter()
    {
        LoadPart(hair, "hair");
        LoadPart(eyes, "eyes");
        LoadPart(mouth, "mouth");
    }
}
