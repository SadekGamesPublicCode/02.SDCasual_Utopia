using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class GuardSC : UnitsNPC
{
    void Start()
    {
        unitType = 1; //Guard
        base.Start();
    }
}
