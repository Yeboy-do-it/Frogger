using System.Collections;
using System.Collections.Generic;
using Unity.Android.Gradle;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SpawnScript : MonoBehaviour
{
    // decorator
    [SerializeField]
    GameObject platformPrefab;

    Vector3 waterpos1 = new(48,24,5);
    Vector3 waterpos2= new(53,24,5);

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(Spawn(platformPrefab,2,5,waterpos1,waterpos2));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator Spawn(
        GameObject obj,
        float delaymin, float delaymax, 
        Vector3 pos1, 
        Vector3? pos2 = null // optional paramater 
        )
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(delaymin, delaymax)
            );
            var pos = pos2 == null ?
                pos1
                : (Random.Range(0,2) == 0 ? pos1 : pos2);

            Instantiate( obj, (Vector3)pos , Quaternion.identity);

        };
    }
}
