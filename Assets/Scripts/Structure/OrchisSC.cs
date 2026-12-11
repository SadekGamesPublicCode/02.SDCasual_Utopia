using System.Collections.Generic;
using UnityEngine;

public class OrchisSC : MonoBehaviour
{
    //Every 1s generate 1 food unit
    [HideInInspector] ArkMakingMNSC gameplayCtr;
    [SerializeField] List<Sprite> sprites = new List<Sprite>();
    void Start()
    {
        gameplayCtr = GameObject.Find("GameplayMN").GetComponent<ArkMakingMNSC>();
        InvokeRepeating(nameof(OnGenerateFood), 0f, 1f);
    }
    void OnGenerateFood()
    {
        gameplayCtr.OnIncreaseFood();
    }
}
