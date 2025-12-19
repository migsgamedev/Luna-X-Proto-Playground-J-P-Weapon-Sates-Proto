[System.Serializable] // <-- This is a magic keyword that tells Unity "This can be turned into JSON."
// This is the blueprint for our save data.
// It does NOTHING except hold information.

public class ExampleData  //We will create instances of class by calling inside other classes.
{
    public int exampleInt;
    public string exampleString;
}


[System.Serializable]
public class SpawnData
{
    public string spawnPointKey;
    public bool facingRight;

    public SpawnData()
    {
        spawnPointKey = "Start";
        facingRight = true;
    }
}

[System.Serializable]
public class CheckPointData
{
    public string sceneToLoad;
    public string checkPointKey;
    public bool facingRight;
    public CheckPointData()
    {
        sceneToLoad = "Level 1";
        checkPointKey = "Check1";
        facingRight = true;
    }
}