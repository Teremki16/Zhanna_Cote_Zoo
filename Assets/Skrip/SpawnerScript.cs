using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class SpawnerScript : MonoBehaviour
{
    [SerializeField] GameObject platformPref;
    [SerializeField] int coubt = 20;
    [SerializeField] float gat = 3f;

    [SerializeField] GameObject coinPref
    void Start()
    {
        for(int i = 1; i < coubt; i++)
        {
            float x = Random.Range(-3, 3);
            Vector3 pos = new Vector3(
                x,
                transform.position.y + gat * i,
                transform.position.z
                );
            Instantiate( platformPref, pos, Quaternion.identity );
        }
    }
}
