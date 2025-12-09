using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

[RequireComponent(typeof(Collider))]
public class TriggerZone : MonoBehaviour
{
    public PostProcessVolume volume;
    public bool useWeight = true; //kiem tra bat/tat PostProcess
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var col = GetComponent<Collider>();
        col.isTrigger = true;

        volume.weight = 0f; //tat post processing khi vua khoi tao
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Player entered zone");
        if (!other.CompareTag("Player")) return;
        volume.weight = 1f;
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log("Player exit zone");
        if (!other.CompareTag("Player")) return;
        volume.weight = 0f;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
