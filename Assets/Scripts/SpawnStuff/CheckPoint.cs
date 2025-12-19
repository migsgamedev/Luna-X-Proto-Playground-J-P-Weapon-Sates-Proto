using System.IO;
using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteR;
    [SerializeField] private Sprite spriteDisabled;
    [SerializeField] private Sprite spriteEnabled;
    [SerializeField] private BoxCollider2D boxCol;
    [SerializeField] private CheckPointData checkPointData;

    private void Start()
    {
        string loadPath = Path.Combine(Application.persistentDataPath, SaveLoadManager.instance.folderName, SaveLoadManager.instance.fileCheckPoint);
        if (File.Exists(loadPath))
        {
            CheckPointData helpCheck = new CheckPointData();
            SaveLoadManager.instance.Load(helpCheck,SaveLoadManager.instance.folderName,SaveLoadManager.instance.fileCheckPoint);
            if(helpCheck.checkPointKey == checkPointData.checkPointKey)
            {
                spriteR.sprite = spriteEnabled;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<ActivateCheckPoint>().checkPoint = this;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<ActivateCheckPoint>().checkPoint = null;
        }
    }

    public void Activate()
    {
        spriteR.sprite = spriteEnabled;
        //Save Data
        SaveLoadManager.instance.Save(checkPointData, SaveLoadManager.instance.folderName, SaveLoadManager.instance.fileCheckPoint);
    }
}
