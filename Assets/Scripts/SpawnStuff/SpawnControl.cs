using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SpawnControl : MonoBehaviour
{
    private Transform player;
    [SerializeField] private SpawnIdentifier[] spawnPoints;
    [SerializeField] private SpawnIdentifier[] spawnCheckPoints;
    private SpawnData spawnData = new SpawnData();
    private CheckPointData checkData = new CheckPointData();
    private bool canLoadFromCheckpoint = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //SaveLoadManager.instance.DeleteFolder(SaveLoadManager.instance.folderName);

        player = FindAnyObjectByType<Player>().transform;
        string loadPath = Path.Combine(Application.persistentDataPath, SaveLoadManager.instance.folderName, SaveLoadManager.instance.fileCheckPoint);

        if (File.Exists(loadPath))
        {
            SaveLoadManager.instance.Load(checkData, SaveLoadManager.instance.folderName, SaveLoadManager.instance.fileCheckPoint);
            if(checkData.sceneToLoad == SceneManager.GetActiveScene().name)
            {
                canLoadFromCheckpoint=true;
            }
        }

        if(SpawnMode.spawnFromCheckPoint == true && canLoadFromCheckpoint == true)
        {
            foreach (SpawnIdentifier spawnID in spawnCheckPoints)
            {
                if (spawnID.spawnKey == checkData.checkPointKey)
                {
                    player.transform.position = spawnID.transform.position;
                    break;

                }
            }
            if (checkData.facingRight == false)
            {
                player.GetComponent<Player>().ForceFlip();
            }
            else
            {
                SpawnMode.spawnFromCheckPoint = false;
            }
        }
        else
        {
            // Create a temporary SpawnData to check if we have saved data
            SpawnData tempData = new SpawnData();

            SaveLoadManager.instance.Load(spawnData, SaveLoadManager.instance.folderName, SaveLoadManager.instance.fileName);

            // Only use the loaded data if we actually have a valid save file
            // Check if the loaded data is different from default (meaning we have a save)
            if (tempData.spawnPointKey != "Start" || !tempData.facingRight)
            {
                spawnData = tempData; // Use the loaded data
            }
            // Otherwise, spawnData keeps its default "Start" values

            // Now position the player based on the spawn data
            foreach (SpawnIdentifier spawnID in spawnPoints)
            {
                if (spawnID.spawnKey == spawnData.spawnPointKey)
                {
                    player.transform.position = spawnID.transform.position;
                    break;

                }
            }
            if (spawnData.facingRight == false)
            {
                player.GetComponent<Player>().ForceFlip();
            }
        }

    }

    
}
