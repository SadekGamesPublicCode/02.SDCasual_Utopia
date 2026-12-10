using System.Collections.Generic;
using UnityEngine;

public class UnitsNPC : MonoBehaviour
{
    [HideInInspector] DataSC data;
    [SerializeField] List<Sprite> unitApparace = new List<Sprite>();
    internal int unitHPBase, unitMoveSpdBase;
    internal int unitType, unitLevel;
    internal virtual void Start()
    {
        data = GameObject.Find("CAN_GenControl").GetComponent<DataSC>();
        OnInitNPC();
    }
    private void OnInitNPC()
    {
        unitLevel = data.pCurArkLevel;
        gameObject.GetComponent<SpriteRenderer>().sprite = unitApparace[unitLevel-1];

        if(unitType == 0)
        {
            unitHPBase = 5;
            unitMoveSpdBase = 10;
        }
        else if(unitType == 1)
        {
            unitHPBase = 10;
            unitMoveSpdBase = 7;
        }
    }
}
