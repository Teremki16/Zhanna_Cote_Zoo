using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerScript : MonoBehaviour
{
    [SerializeField] GameObject platformPref;
    [SerializeField] int count = 20;
    [SerializeField] float gap = 3f;

    [SerializeField] GameObject coinPref;
    [SerializeField] GameObject[] bonusPlatforms;

    void Start()
    {
        for(int i = 1; i < count; i++)
        {
            float x = Random.Range(-3, 3);
            Vector3 pos = new Vector3(
                x,
                transform.position.y + gap * i,
                transform.position.z
                );
            if (Random.Range(0f, 1f) > 0.25f)
            {
                Instantiate(platformPref, pos, Quaternion.identity);
            }
            else
            {
                int index = Random.Range(0, bonusPlatforms.Length);
                Instantiate(bonusPlatforms[index], pos, Quaternion.identity);
            }
            if (i % 5 == 0) Instantiate(
                coinPref,
                pos + Vector3.up,
                Quaternion.identity
                );
        }
    }
}
