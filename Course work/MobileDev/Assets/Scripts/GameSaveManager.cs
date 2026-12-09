using System.IO;
using UnityEngine;

public class GameSaveManager : MonoBehaviour
{
    static GameObject Self;
    [SerializeField]
    public SaveData data;
    // the file path where to save data
    // the real directiory of persistantDataPath
    static string dir;
    // initilasez the dir value if it is null
    public static void InIt() { if (dir == null) dir = Application.persistentDataPath; }
    // gets the value of dir
    public static string Dir { get { InIt();return dir; } }
    public static string PathFor(string file) => Path.Combine(Dir, file);
    public static string MainPath(string slot = DefaultSlot) => PathFor(slot + ".Json");
    public static string TempPath(string slot =TempSlot) => PathFor(slot + ".Tmp");
    public static string BackupPath(string slot) => PathFor(slot + ".Tmp");
    public static bool Exists(string slot =DefaultSlot) => File.Exists(MainPath(slot));



    public const string DefaultSlot = "save";
    public const string TempSlot = "save";
    public const string BackUp = "save";

    private void Awake()
    {
        if (!Exists(DefaultSlot))
        {
            File.Create(MainPath());
        }
        if (Self != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Self = gameObject;
            DontDestroyOnLoad(Self);
            ReadData();
        }
    }
    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            Debug.Log("Save");
            SaveData();
        }
    }
    
    public void SaveData()
    {

        data.saveCounter++; 
        Debug.Log(MainPath());
        if (!Exists(DefaultSlot))
        {
            File.Create(MainPath());
        }
        string json = JsonUtility.ToJson(data, prettyPrint: true);
        Debug.Log(json);
        File.WriteAllText(MainPath(), json);
    }
    public void ReadData() 
    {
        if (Exists())
        {
            data = JsonUtility.FromJson<SaveData>(File.ReadAllText(MainPath()));
        }
    }
    public void DeleteSave()
    {
        if (Exists())
        {
            File.Delete(MainPath());
            data = new SaveData();
        }
    }
}
