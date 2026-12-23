using UnityEngine;
using UnityEngine.InputSystem;
public class SpawnManager : MonoBehaviour
{
   public GameObject[] animalPrefabs;
   public InputAction spawnAction;
    void Start()
    {
        spawnAction.Enable();
    }

    
    void Update()
    {
        if (spawnAction.triggered)
        {
            Instantiate(animalPrefabs[Random.Range(0,animalPrefabs.Length)], new Vector3(Random.Range(-15,15), 0f, 21), animalPrefabs[0].transform.rotation);
        }
    }
}
