using DG.Tweening.Plugins.Core.PathCore;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    [HideInInspector] DataSC dataCtr;
    [HideInInspector] BuildSysSC buildSysCtr;
    string pathResource, pathStructure;
    void Awake()
    {
        pathResource = Application.persistentDataPath + "/dataRes.json";
        pathStructure = Application.persistentDataPath + "/dataStruct.json";
        dataCtr = GameObject.Find("CAN_GenControl").GetComponent<DataSC>();
    }
    private void Start()
    {
        dataCtr.OnLoadInventory();
    }
    public void OnAssignBuildSys()
    {
        buildSysCtr = GameObject.Find("BuildSystemMN").GetComponent<BuildSysSC>();
        if(buildSysCtr != null) buildSysCtr.OnLoadStrucData();
    }
    #region Handle Save JSON
    public void OnSaveResourceData(int[] array)
    {
        InventoryData data = LoadResourceData();
        data.resourceDatas = array;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(pathResource, json);
    }
    public void OnSaveStructData(int level, int[] arr)
    {
        BuildingData data = LoadStructData();
        if (level == 1) { data.lv01StructAmount = arr; }
        else if (level == 2) { data.lv02StructAmount = arr; }
        else if (level == 3) { data.lv03StructAmount = arr; }
        else if(level == 4) { data.lv04StructAmount = arr; }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(pathStructure, json);
    }
    public void OnResetAll()
    {
        InventoryData data = LoadResourceData();
        int[] b = { 0, 0, 0, 0, 0, 0 };
        data.resourceDatas = b;

        BuildingData dataStruct = LoadStructData();
        int[] arrStructLv1 = { 0, 0, 0, 0 };
        int[] arrStructLv2 = { 0, 0, 0, 0, 0 };
        int[] arrStructLv3 = { 0, 0, 0, 0, 0, 0 };
        int[] arrStructLv4 = { 0, 0, 0, 0 };
    }
    #endregion
    public InventoryData LoadResourceData()
    {
        if (File.Exists(pathResource))
        {
            string json = File.ReadAllText(pathResource);
            return JsonUtility.FromJson<InventoryData>(json);
        }
        else
        {
            Debug.Log("No save file found");
            // 1. Create default data
            InventoryData jsonRes = new InventoryData();

            // 2. THIS creates and saves the file to your hard drive so it's there next time!
            string json = JsonUtility.ToJson(jsonRes, true);
            File.WriteAllText(pathStructure, json);
            print("ReInit JSON Resource");
            return new InventoryData();
        }
    }
    public BuildingData LoadStructData()
    {
        if (File.Exists(pathStructure))
        {
            string json = File.ReadAllText(pathStructure);
            return JsonUtility.FromJson<BuildingData>(json);
        }
        else
        {
            Debug.Log("No save file found");
            // 1. Create default data
            BuildingData jsonStruct = new BuildingData();

            // 2. THIS creates and saves the file to your hard drive so it's there next time!
            string json = JsonUtility.ToJson(jsonStruct, true);
            File.WriteAllText(pathStructure, json);
            print("ReInit JSON Struct");
            return new BuildingData();
        }
    }
}
