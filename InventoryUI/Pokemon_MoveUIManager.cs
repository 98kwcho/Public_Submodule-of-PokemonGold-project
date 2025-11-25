using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using JetBrains.Annotations;
using System;
using UnityEngine.SceneManagement;

public class Pokemon_MoveUIManager : MonoBehaviour
{
    public enum PokemonMoveUIState
    {
        Unknown = 0,
        Pokemon = 1,
        Switch,
        ETC
    }

    public RectTransform uiImage01;
    public RectTransform uiImage02;
    public RuntimeAnimatorController[] PokemonIcons;
    public Animator Pokemon;

    public Text PokemonName;

    public Text[] skillName;
    public Text[] ppPoints;
    public Text   typeName;
    public Text   attkValue;
    public Text   skillDescription;

    public GameObject[] UIPanels;

    public float moveDistance = 16.0f;

    public PokemonMoveUIState UIstate;

    public Sprite[] ArrowSprites;

    int select_Index = 0;
    int switch_Index = 0;

    // Start is called before the first frame update
    void Start()
    {

        TextUpdate();

        UIstate = PokemonMoveUIState.Pokemon;
    }

    // Update is called once per frame
    void Update()
    {
        switch (UIstate)
        {
            case PokemonMoveUIState.Unknown:
                break;
            case PokemonMoveUIState.Pokemon:
                {
                    if (Input.GetKeyDown(KeyCode.UpArrow))
                    {
                        if (uiImage01.localPosition.y < 45)
                        {
                            uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                            select_Index--;

                            // TODO : 텍스트 내용 변경
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.DownArrow))
                    {
                        if (uiImage01.localPosition.y > -3)
                        {
                            if (Managers.Data.poketmonData[Managers.Data.PlayerInfo.selectedMonSerialNum].skillList.Count < 4)
                            {
                                if(select_Index < Managers.Data.poketmonData[Managers.Data.PlayerInfo.selectedMonSerialNum].skillList.Count - 1)
                                {
                                    uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                    select_Index++;

                                    // TODO : 텍스트 내용 변경
                                }
                            }

                            else
                            {
                                uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                select_Index++;

                                // TODO : 텍스트 내용 변경
                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.LeftArrow))
                    {
                        for (int i = 0; i < Managers.Data.PlayerInfo.pokemonListTest.Count; i++)
                        {
                            if (Managers.Data.PlayerInfo.pokemonListTest[i].Equals(Managers.Data.PlayerInfo.selectedMonSerialNum))
                            {
                                if (i > 0)
                                {
                                    Managers.Data.PlayerInfo.selectedMonSerialNum = Managers.Data.PlayerInfo.pokemonListTest[i - 1];

                                    this.TextUpdate();

                                    break;
                                }

                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.RightArrow))
                    {
                        for (int i = 0; i < Managers.Data.PlayerInfo.pokemonListTest.Count; i++)
                        {
                            if (Managers.Data.PlayerInfo.pokemonListTest[i].Equals(Managers.Data.PlayerInfo.selectedMonSerialNum))
                            {
                                if (i < Managers.Data.PlayerInfo.pokemonListTest.Count - 1)
                                {
                                    Managers.Data.PlayerInfo.selectedMonSerialNum = Managers.Data.PlayerInfo.pokemonListTest[i + 1];

                                    this.TextUpdate();

                                    break;
                                }

                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.Z))
                    {
                        // TextBox 내용 변경
                        Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");

                        uiImage02.gameObject.SetActive(true);

                        if (select_Index == 0)
                        {
                            uiImage02.localPosition = new Vector3(uiImage02.localPosition.x, 45 - moveDistance, 0);
                            switch_Index = 1;
                        }
                        else
                        {
                            uiImage02.localPosition = new Vector3(uiImage02.localPosition.x, 45, 0);
                            switch_Index = 0;
                        }

                        uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[1];
                        UIstate = PokemonMoveUIState.Switch;
                    }

                    if (Input.GetKeyDown(KeyCode.X))
                    {
                        Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                        Pokemon_SelectUIManager.isInputBlocked = false;
                        Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_MoveUIScene");
                        SceneManager.UnloadSceneAsync(sceneToUnload);
                    }
                }
                break;
            case PokemonMoveUIState.Switch:
                {
                    if (Input.GetKeyDown(KeyCode.UpArrow))
                    {
                        if (uiImage02.localPosition.y < 45)
                        {
                            if (switch_Index - 1 == select_Index)
                            {
                                if (select_Index != 0)
                                {
                                    uiImage02.localPosition += new Vector3(0, moveDistance * 2, 0);
                                    switch_Index = switch_Index - 2;
                                }
                            }

                            else
                            {
                                uiImage02.localPosition += new Vector3(0, moveDistance, 0);
                                switch_Index--;
                            }

                        }
                    }

                    if (Input.GetKeyDown(KeyCode.DownArrow))
                    {
                        if (uiImage02.localPosition.y > -3)
                        {
                            if (Managers.Data.poketmonData[Managers.Data.PlayerInfo.selectedMonSerialNum].skillList.Count < 4)
                            {
                                if (switch_Index < Managers.Data.poketmonData[Managers.Data.PlayerInfo.selectedMonSerialNum].skillList.Count - 1)
                                {
                                    if (switch_Index + 1 == select_Index)
                                    {
                                        if (select_Index != Managers.Data.poketmonData[Managers.Data.PlayerInfo.selectedMonSerialNum].skillList.Count - 1)
                                        {
                                            uiImage02.localPosition += new Vector3(0, -moveDistance * 2, 0);
                                            switch_Index = switch_Index + 2;
                                        }
                                    }

                                    else
                                    {
                                        uiImage02.localPosition += new Vector3(0, -moveDistance, 0);
                                        switch_Index++;
                                    }
                                }
                            }

                            else
                            {
                                if (switch_Index + 1 == select_Index)
                                {
                                    if (select_Index != Managers.Data.poketmonData[Managers.Data.PlayerInfo.selectedMonSerialNum].skillList.Count - 1)
                                    {
                                        uiImage02.localPosition += new Vector3(0, -moveDistance * 2, 0);
                                        switch_Index = switch_Index + 2;
                                    }
                                }

                                else
                                {
                                    uiImage02.localPosition += new Vector3(0, -moveDistance, 0);
                                    switch_Index++;
                                }
                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.Z))
                    {
                        Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                        var temp = Managers.Data.poketmonData[Managers.Data.PlayerInfo.selectedMonSerialNum].skillList[switch_Index];

                        Managers.Data.poketmonData[Managers.Data.PlayerInfo.selectedMonSerialNum].skillList[switch_Index] = Managers.Data.poketmonData[Managers.Data.PlayerInfo.selectedMonSerialNum].skillList[select_Index];
                        Managers.Data.poketmonData[Managers.Data.PlayerInfo.selectedMonSerialNum].skillList[select_Index] = temp;

                        TextUpdate();

                        uiImage02.gameObject.SetActive(false);
                        uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[0];

                        UIstate = PokemonMoveUIState.Pokemon;
                    }

                    if (Input.GetKeyDown(KeyCode.X))
                    {
                        uiImage02.gameObject.SetActive(false);
                        uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[0];

                        UIstate = PokemonMoveUIState.Pokemon;
                    }
                }
                break;
            case PokemonMoveUIState.ETC:
                break;
        }

      
    }

    void TextUpdate()
    {
        MonBase tmpMon = new MonBase();
        tmpMon.SetMonster(Managers.Data.PlayerInfo.selectedMonSerialNum);

        Pokemon.runtimeAnimatorController = PokemonIcons[IconDisplayerManager.IconAnimation(tmpMon.monID)];

        PokemonName.text = tmpMon.monName;

        // 이름 텍스트, pp포인트 텍스트들 초기화
        for (int i = 0; i < skillName.Length; i++)
        {
            skillName[i].text = "--";
            ppPoints[i].text = "--";
        }

        // 이름, pp포인트 작성
        for (int i = 0; i < tmpMon.skillList.Count; i++)
        {
            skillName[i].text = tmpMon.skillList[i].skillId.ToString();
            ppPoints[i].text = "PP  " + tmpMon.skillList[i].pp.ToString() + " / " + tmpMon.skillList[i].maxPP.ToString();
        }

        typeName.text = "--";

        attkValue.text = "--";

        skillDescription.text = ""; // skillList에서 추가 또는 skillData에서 받아와야함.
                                             //Inventory_Pokemon.Instance.selectedMonBase.skillList[select_Index].
    }
}
