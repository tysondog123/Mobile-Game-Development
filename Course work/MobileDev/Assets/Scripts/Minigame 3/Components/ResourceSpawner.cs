using UnityEngine;

class ResourceSpawner : Component
{
    [SerializeField]
    GameObject Resource;
    GameObject SpawnedResource;
    public int spawnDelay;
    int Timer =-1;
    public override int Activate()
    {
        if(Timer < 0)
        {
            Timer = spawnDelay;
        }
        if (Timer>=spawnDelay)
        {
            SpawnedResource = gridManager.addItemToGrid(transform.position + (Vector3) handDirection, Resource);
            Timer =0;
        }
        else
        {
            Timer++;
        }
        return 0;
    }
}
