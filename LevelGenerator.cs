using UnityEngine;
using System.Collections.Generic;

public class LevelGenerator : MonoBehaviour
{
   [SerializeField] GameObject chunkPrefab;
   [SerializeField] int startingChunksAmount = 12;
   [SerializeField] Transform chunkParent;
   [SerializeField] float chunkLength = 10f;
   [SerializeField] float moveSpeed = 8f;
   List<GameObject> chunks = new List<GameObject>();

  // 0 refrences
   void Start () 
   {
    SpawnStartingChunks();
   }

  // 0 refrences
   void Update()
   {
    MoveChunks();
   }

  // 1 refrence
   void SpawnStartingChunks()
   {
    for (int i = 0; i < startingChunksAmount; i++)
    {
      SpawnChunk();
    }
   }

  //  2 refrence
  private void SpawnChunk()
  {
    float spawnPositionZ = CalculateSpawnPositionZ();

    Vector3 chunkSpawnPos = new Vector3(transform.position.x, transform.position.y, spawnPositionZ);
    GameObject newChunk = Instantiate(chunkPrefab, chunkSpawnPos, Quaternion.identity, chunkParent);

    chunks.Add(newChunk);
  }

  // 1 refrence
  float CalculateSpawnPositionZ()
  {
    float spawnPositionZ;

    if (chunks.Count == 0)
    {
      spawnPositionZ = transform.position.z;
    }
    else
    {
      spawnPositionZ = chunks[chunks.Count - 1].transform.position.z + chunkLength;
    }

    return spawnPositionZ;
  }

  // 1 refrence
  void MoveChunks()
  {
    for (int i = 0; i < chunks.Count; i++)
    {
      GameObject chunk = chunks[i];
      chunk.transform.Translate(-transform.forward * (moveSpeed * Time.deltaTime));

      if (chunk.transform.position.z <= Camera.main.transform.position.z - chunkLength)
      {
        chunks.Remove(chunk);
        Destroy(chunk);
        SpawnChunk();
      }
    }
  }
}   
