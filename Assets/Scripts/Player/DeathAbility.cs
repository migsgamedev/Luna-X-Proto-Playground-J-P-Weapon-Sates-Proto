using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathAbility : BaseAbility     
{
    public override void EnterAbility()
    {
        SpawnMode.spawnFromCheckPoint = true;
        player.gatherInput.DisablePlayerMap();
        linkedPhysics.ResetVelocity();
        if (linkedPhysics.isGrounded)
        {
            linkedAnimator.SetBool("Death", true);
        }
        else
        {
            //Air Death animation for example
            linkedAnimator.SetBool("Death", true);
        }
    }

    public void ResetGame()
    {
        string loadPath = Path.Combine(Application.persistentDataPath, SaveLoadManager.instance.folderName, SaveLoadManager.instance.fileCheckPoint);

        if (File.Exists(loadPath))
        {
            CheckPointData checkData = new CheckPointData();
            SaveLoadManager.instance.Load(checkData, SaveLoadManager.instance.folderName, SaveLoadManager.instance.fileCheckPoint);
            LevelManager.instance.LoadLevelString(checkData.sceneToLoad);
        }
        else
        {
            LevelManager.instance.RestartLevel();
        }
            
    }
}
