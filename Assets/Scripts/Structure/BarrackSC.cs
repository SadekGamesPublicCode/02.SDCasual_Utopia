using UnityEngine;

public class BarrackSC : MonoBehaviour
{
    [HideInInspector] DataSC data;
    int housingCapacity;
    void Start()
    {
        data = GameObject.Find("CAN_GenControl").GetComponent<DataSC>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnIncreaseBarrackCap() => housingCapacity += 10;
}
