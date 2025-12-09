using UnityEngine;
using System.Collections;

public class SpawnBoots : MonoBehaviour
{
    public GameObject bootsPrefab;
    public float respawnTime = 0f;

    private GameObject currentBoots;

    void Start()
    {
        SpawnBootsOnce();
    }

    void SpawnBootsOnce()
    {
        if (currentBoots == null)
        {
            currentBoots = Instantiate(bootsPrefab, transform.position, Quaternion.identity);
        }
    }
    
    public void BootsCheck()
    {
        currentBoots = null;
        StartCoroutine(Respawn());
    }

    private IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnTime);
        SpawnBootsOnce();
    }
}