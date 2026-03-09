public GameObject goblinPrefab;
public GameObject orcPrefab;
private Vector3 spawnOffset = new Vector3(0, 1, 0);

void SpawnEntity(GameObject entityPrefab) 
{
    Vector3 spawnPosition = transform.position + spawnOffset;
    Instantiate(entityPrefab, spawnPosition, Quaternion.identity);
    PlaySpawnParticle(spawnPosition);
}

void SpawnGoblin() 
{
    SpawnEntity(goblinPrefab);
}

void SpawnOrc() 
{
    SpawnEntity(orcPrefab);
}