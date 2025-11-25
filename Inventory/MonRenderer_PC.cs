using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum MonSpriteType_PC { None, Front1, Front2, Back }
public enum MonSpriteColor_PC { Normal, Shiny, Black }

public class MonRenderer_PC : MonoBehaviour
{
    public MonBase monBase;
    public Image monRenderer;
    public int monDictNo;
    public MonSpriteType_PC monSpriteType;
    public MonSpriteColor_PC monSpriteColor;
    public Sprite monSprite;
    public List<Sprite> monSprites;
    private List<string> fpList = new List<string>(new string[]
        {
            "_footprint",
            "_front1_normal", "_front1_shiny", "_front1_black",
            "_front2_normal", "_front2_shiny", "_front2_black",
            "_back_normal", "_back_shiny", "_back_black"
        });


    private void Start()
    {
        monRenderer = GetComponent<Image>();
        monBase = new MonBase();
        monBase.SetMonster(Managers.Data.PlayerInfo.poketmonBoxData.pokeBoxDatas[PCWithdraw_UIManager.boxnum].slotNum[PCWithdraw_UIManager.index]);
        monDictNo = (int)monBase.monID;
        foreach (var i in fpList)
        {
            monSprites.Add(Resources.Load<Sprite>($"Sprite/Monster/{monDictNo.ToString("D4")}{i}"));
            //print($"Sprite/Monster/{monDictNo.ToString("D4")}{i}");
        }

        monSprite = monSprites[(((int)monSpriteType - 1) * 3) + (int)monSpriteColor + 1];

        monRenderer.sprite = monSprite;
    }

    public void init()
    {
        if(PCWithdraw_UIManager.index != -100)
        {
            monRenderer = GetComponent<Image>();
            monBase = new MonBase();
            monBase.SetMonster(Managers.Data.PlayerInfo.poketmonBoxData.pokeBoxDatas[PCWithdraw_UIManager.boxnum].slotNum[PCWithdraw_UIManager.index]);
            monDictNo = (int)monBase.monID;
            monSprites.Clear();
            foreach (var i in fpList)
            {
                monSprites.Add(Resources.Load<Sprite>($"Sprite/Monster/{monDictNo.ToString("D4")}{i}"));
                //print($"Sprite/Monster/{monDictNo.ToString("D4")}{i}");
            }

            monSprite = monSprites[(((int)monSpriteType - 1) * 3) + (int)monSpriteColor + 1];

            monRenderer.sprite = monSprite;
        }

    }

    public void ChangeMonSpriteTypeColor(MonSpriteType_state monSpriteType, MonSpriteColor_state monSpriteColor)
    {
        monSprite = monSprites[(((int)monSpriteType - 1) * 3) + (int)monSpriteColor + 2];
        monRenderer.sprite = monSprite;
    }
}
