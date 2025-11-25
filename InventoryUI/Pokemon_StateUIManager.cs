using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Pokemon_StateUIManager : MonoBehaviour
{
    public Image BackGround;
    public Sprite[] BackGrounds;

    public GameObject[] UIPanels;

    public Image isShiny;

    public Slider hpSlider;
    public Sprite[] sprites;
    public Image fillImages;

    public Text MonName1, MonName2, MonNum, MonLv, HpCurr, HpMax, Status, Type,
        CurrEXP, NeedExp, NextLv;

    public Text Item;
    public Text[] Skills;
    public Text[] PPs;

    public Text[] Stats;

    public Text OriginNum;
    public Text PlayerName;

    public Image LvMark01, LvMark02, FeMaleMark, MaleMark;

    int backGroundsNum = 0;

    // Start is called before the first frame update
    void Start()
    {
        var selectedMonster = new MonBase();
        selectedMonster.SetMonster(Managers.Data.PlayerInfo.selectedMonSerialNum);


        isShiny.gameObject.SetActive(selectedMonster.isShiny);

        MonName1.text = selectedMonster.monName;
        MonName2.text = selectedMonster.monName;

        MonLv.text = selectedMonster.lv.ToString();
        MonNum.text = ((int)selectedMonster.monID).ToString();

        HpCurr.text = (selectedMonster.hpCurrent).ToString();
        HpMax.text =  selectedMonster.statResult[0].ToString();

        hpSlider.value = (float)(selectedMonster.hpCurrent) / (float)(selectedMonster.statResult[0]);
        
        hpSlider.onValueChanged.AddListener(delegate { OnSliderValueChanged(); });        
        OnSliderValueChanged(); // 시작할 때도 호출해서 초기 스프라이트 설정

        Status.text = "OK";

        Type.text = "";
        for(int i = 0; i < selectedMonster.monType.Count; i++)
        {
            switch (selectedMonster.monType[i])
            {
                case TypeId.None:
                    Type.text += " None";
                    break;
                case TypeId.Normal:
                    Type.text += " Normal";
                    break;
                case TypeId.Fire:
                    Type.text += " Fire";
                    break;
                case TypeId.Water:
                    Type.text += " Water";
                    break;
                case TypeId.Grass:
                    Type.text += " Grass";
                    break;
                case TypeId.Electric:
                    Type.text += " Electric";
                    break;
                case TypeId.Ice:
                    Type.text += " Ice";
                    break;
                case TypeId.Fighting:
                    Type.text += " Fighting";
                    break;
                case TypeId.Poison:
                    Type.text += " Poison";
                    break;
                case TypeId.Ground:
                    Type.text += " Ground";
                    break;
                case TypeId.Flying:
                    Type.text += " Flying";
                    break;
                case TypeId.Psychic:
                    Type.text += " Psychic";
                    break;
                case TypeId.Bug:
                    Type.text += " Bug";
                    break;
                case TypeId.Rock:
                    Type.text += " Rock";
                    break;
                case TypeId.Ghost:
                    Type.text += " Ghost";
                    break;
                case TypeId.Dragon:
                    Type.text += " Dragon";
                    break;
                case TypeId.Dark:
                    Type.text += " Dark";
                    break;
                case TypeId.Steel:
                    Type.text += " Steel";
                    break;
            }
        }

        CurrEXP.text = selectedMonster.exp.ToString();
        NeedExp.text = (selectedMonster.expMax - selectedMonster.exp).ToString(); 
        NextLv.text = selectedMonster.lv + 1.ToString();

        if (selectedMonster.MonGender == Gender.F)
        { 
            FeMaleMark.gameObject.SetActive(true);
            MaleMark.gameObject.SetActive(false);
        }
        else if (selectedMonster.MonGender == Gender.M)
        {
            FeMaleMark.gameObject.SetActive(false);
            MaleMark.gameObject.SetActive(true);
        }
        else
        {
            FeMaleMark.gameObject.SetActive(false);
            MaleMark.gameObject.SetActive(false);
        }

        for(int i = 0; i < selectedMonster.skillList.Count; i++) 
        {
            Skills[i].text =    selectedMonster.skillList[i].skillId.ToString();
            PPs[i].text = "PP  " + selectedMonster.skillList[i].pp.ToString() + " / " + selectedMonster.skillList[i].maxPP.ToString();
        }

        OriginNum.text = "test"; // 포켓몬가 가지는 고유넘버 받아올 필요
        PlayerName.text = "testplay"; // 플레이어의 정보 받아오기

        for(int i = 1; i < 6; i++)
        {
            Stats[i-1].text = selectedMonster.statResult[i].ToString();  
        }
    }

    // Update is called once per frame
    void Update()
    {

        // 왼쪽 키를 눌릴 경우
        if(Input.GetKeyDown(KeyCode.LeftArrow)) 
        {
            if(backGroundsNum > 0) 
            {
                UIPanels[backGroundsNum].gameObject.SetActive(false);
                backGroundsNum--;
                UIPanels[backGroundsNum].gameObject.SetActive(true);
                BackGround.sprite = BackGrounds[backGroundsNum];
            }
        }

        // 오른쪽 키를 눌릴 경우
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (backGroundsNum < BackGrounds.Length - 1)
            {
                UIPanels[backGroundsNum].gameObject.SetActive(false);
                backGroundsNum++;
                UIPanels[backGroundsNum].gameObject.SetActive(true);
                BackGround.sprite = BackGrounds[backGroundsNum];
            }
        }

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
            Pokemon_SelectUIManager.isInputBlocked = false;
            Scene sceneToUnload = SceneManager.GetSceneByName(("Pokemon_StateUIScene"));
            SceneManager.UnloadSceneAsync(sceneToUnload);
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
            Pokemon_SelectUIManager.isInputBlocked = false;
            Scene sceneToUnload = SceneManager.GetSceneByName(("Pokemon_StateUIScene"));
            SceneManager.UnloadSceneAsync(sceneToUnload);
        }
    }

    void OnSliderValueChanged()
    {
        // 슬라이더의 value 값을 0~1 범위로 받음
        float value = hpSlider.value;

        // 0~1 사이의 슬라이더 값을 0~2 범위로 변환하여 인덱스로 사용
        int spriteIndex = Mathf.FloorToInt(value * 5);

        // 해당 슬라이더의 fill 이미지의 스프라이트를 변경
        fillImages.sprite = sprites[spriteIndex];
    }
}
