using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildSysSC : MonoBehaviour
{
    [HideInInspector] SaveSystem saveSys;

    [SerializeField] List<GameObject> listTowerPos = new List<GameObject>(); //Outer Tower
    [SerializeField] List<GameObject> listHouse = new List<GameObject>(); //House
    [SerializeField] List<GameObject> listWheatCropPos = new List<GameObject>(); //Crop
    [SerializeField] List<GameObject> listFruitsCropPos = new List<GameObject>(); //Fruits
    [SerializeField] List<GameObject> listLivestockPos = new List<GameObject>(); //Silo

    [SerializeField] GameObject woodWorkshop;
    [SerializeField] GameObject townhall ,bakery, schoolV1, blacksmith;
    [SerializeField] GameObject market, docks, schoolV2, barrackA, barrackB, trainningYard;
    [SerializeField] GameObject chapel, medicare, scholV3;

    private int[] level01LitmitBuild = { 3, 10, 1, 4 }; //House - Farm - Lumber - Silo
    private int[] level02LitmitBuild = { 1, 10, 1, 1, 1 }; //TownHall - Orchad - Bakery - SchoolV1 - Blacksmith
    private int[] level03LitmitBuild = { 1, 1, 1, 8, 3, 3 }; //Market - Dock - SchoolV2 - DefTower - Barrack - TrainningYard
    private int[] level04LitmitBuild = { 3, 1, 1, 1 }; //HouseV2 - Chapel - Medicare - SchoolV3

    private int[] lv01StructAmount = { };
    private int[] lv02StructAmount = { };
    private int[] lv03StructAmount = { };
    private int[] lv04StructAmount = { };
    void Start()
    {
        saveSys = GameObject.Find("CAN_GenControl").GetComponent<SaveSystem>();
        saveSys.OnAssignBuildSys();
    }
    public void OnLoadStrucData()
    {
        BuildingData structLoad = saveSys.LoadStructData();

        lv01StructAmount = structLoad.lv01StructAmount;
        lv02StructAmount = structLoad.lv02StructAmount;
        lv03StructAmount = structLoad.lv03StructAmount;
        lv04StructAmount = structLoad.lv04StructAmount;

        OnHandleActiveStructuOnLoad();
    }
    public void OnBuildStruct(int a)
    {
        
    }

    private void OnHandleCaculating(int wood, int stone, int iron, int coin)
    {

    }
    bool IsAllowBuild(int wood, int stone, int iron, int coin)
    {
        return true;
    }
    public void OnHandleActiveStructuOnLoad()
    {
        print("in OnHandleActiveStructuOnLoad");
        #region Lv1
        //House Lv1
        if (lv01StructAmount[0] > 0) listHouse[0].SetActive(true);
        else if (lv01StructAmount[0] == 2) listHouse[1].SetActive(true);
        else if (lv01StructAmount[0] == 3) listHouse[2].SetActive(true);

        //Farm Wheat
        if (lv01StructAmount[1] > 0)
        {
            for(int i = 0; i < lv01StructAmount[1]; i++)
            {
                listWheatCropPos[i].SetActive(true);
            }
        }

        //Lumber
        if (lv01StructAmount[2] == 1) { woodWorkshop.SetActive(true);}
        #endregion

        #region Lv2
        //Townhall
        if (lv02StructAmount[0] == 1) { townhall.SetActive(true); }

        //Orchad
        if (lv02StructAmount[1] > 0)
        {
            for (int i = 0; i < lv02StructAmount[1]; i++)
            {
                listFruitsCropPos[i].SetActive(true);
            }
        }

        //Bakery
        if (lv02StructAmount[2] == 1) { }

        //School
        if (lv02StructAmount[3] == 1) { }
        //Blacksmith
        if (lv02StructAmount[4] == 1) { }
        #endregion

        #region Lv3
        //Market
        if (lv03StructAmount[0] == 1) { townhall.SetActive(true); }
        //Dock
        if (lv03StructAmount[1] == 1) { docks.SetActive(true); }
        //SchoolV2
        if (lv03StructAmount[2] == 1) { schoolV2.SetActive(true); }
        //DefTower
        if (lv03StructAmount[3] > 0)
        {
            for (int i = 0; i < lv03StructAmount[1]; i++)
            {
                listTowerPos[i].SetActive(true);
            }
        }
        //Barrack
        if (lv03StructAmount[4] == 1) 
        {
            barrackA.SetActive(true);
        }
        else if(lv03StructAmount[4] == 2)
        {
            barrackA.SetActive(true);
            barrackB.SetActive(true);
        }
        //TrainningTard
        if (lv03StructAmount[5] == 1) { trainningYard.SetActive(true); }
        #endregion

        #region Lv4
        //HOuse V2
        if (lv04StructAmount[0] > 0) listHouse[3].SetActive(true);
        else if (lv04StructAmount[0] == 2) listHouse[4].SetActive(true);
        else if (lv04StructAmount[0] == 3) listHouse[5].SetActive(true);

        //Chapel
        if (lv04StructAmount[2] == 1) { chapel.SetActive(true); }

        //Medicare
        if (lv04StructAmount[2] == 1) { medicare.SetActive(true); }

        //SchoolV3
        if (lv04StructAmount[2] == 1) { scholV3.SetActive(true); }
        #endregion
    }
}
