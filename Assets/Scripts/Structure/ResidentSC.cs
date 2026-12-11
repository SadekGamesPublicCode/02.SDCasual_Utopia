using System;
using UnityEngine;

public class ResidentSC : MonoBehaviour
{
    public int houseLv;
    public PeasantSC civilianToSpawn;

    [HideInInspector] DataSC data;
    int housingCapacity;
    void Start()
    {
        data = GameObject.Find("CAN_GenControl").GetComponent<DataSC>();
        Invoke(nameof(SpawnCivilian), 1f);
    }
    void SpawnCivilian()
    {
        Instantiate(civilianToSpawn, transform.position, Quaternion.identity);
    }
    void Update()
    {
        
    }
}
