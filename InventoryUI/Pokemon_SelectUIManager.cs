using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor.Animations;
#endif

public class Pokemon_SelectUIManager : MonoBehaviour
{
    public static int result_serialNum = 0; 
    public static bool isOpenPokemonUI;
    public static ItemId UsedItemId;
    public static bool isInputBlocked = false;

    // BackGround UI 관련
    public RuntimeAnimatorController[] PokemonIcons; 
    public Animator[] Pokemons;
    public Image[] Pokemons_item;
    public Text[] Pokemons_Name;
    public Text[] Pokemons_CurrHP;
    public Text[] Pokemons_MaxHP;
    public Text[] Pokemons_LV;
    public Text[] Pokemons_slash;
    public Image[] Pokemons_LVText;
    public Sprite[] ArrowSprites;
    public Sprite[] itemBoxes;

    public Slider[] sliders;          // 6개의 슬라이더 배열
    public Image[] fillImages;        // 6개의 fill 이미지 배열
    public Sprite[] sprites;          // 스프라이트 배열 (각 슬라이더에 적용할 스프라이트)

    public Text MainText;

    public Text[] Pokemon_DownText;

    // Select 관련
    public Image Pokemon_Select;
    public Image Pokemon_Select_Item;
    public Image Pokemon_Change;
    
    public RectTransform uiImage01;
    public RectTransform uiImage02;
    public RectTransform uiImage03;
    public RectTransform uiImage04;
    public RectTransform uiImage05;

    public float moveDistance = 16.0f;

    int spIndex = 0;
    int spIndex_switch = 0;
    int select_category = 0;
    int select_item_category = 0;
    int change_index = 0;
    int pokemon_count = 0;
    bool isAllDone = false;

    private void OnEnable()
    {
        isOpenPokemonUI = true;
    }

    private void OnDisable()
    {
        isOpenPokemonUI = false;
        Debug.Log(isOpenPokemonUI);
    }

    void Start()
    {
        for(int i = 0; i < Managers.Data.PlayerInfo.pokemonListTest.Count; i++)
        {
            if (Managers.Data.PlayerInfo.pokemonListTest[i] != -1)
            {
                pokemon_count++;
            }
        }

        Debug.Log($"CurrentState : {Managers.Data.PlayerInfo.pokemonUIState}");

        SceneUpdate();

        MainText.text = "Choose a POKEMON";

        //=============================

        // 각 슬라이더에 대해 onValueChanged 리스너 설정
        for (int i = 0; i < sliders.Length; i++)
        {
            int index = i;  // 클로저 문제 방지
            sliders[index].onValueChanged.AddListener(delegate { OnSliderValueChanged(index); });
            OnSliderValueChanged(index); // 시작할 때도 호출해서 초기 스프라이트 설정
        }

    }

    private void Update()
    {
        if (isInputBlocked)
        {
            return;
        }

        switch (Managers.Data.PlayerInfo.pokemonUIState)
        {
            case PokemonUIState.Unknown:
                break;
            case PokemonUIState.Pokemon:
                {
                    // 포켓몬을 선택 했을 경우
                    if (Pokemon_Select.gameObject.activeSelf)
                    {
                        if (Input.GetKeyDown(KeyCode.UpArrow))
                        {
                            if (uiImage02.localPosition.y < 28)
                            {
                                uiImage02.localPosition += new Vector3(0, moveDistance, 0);
                                select_category--;
                            }
                        }

                        if (Input.GetKeyDown(KeyCode.DownArrow))
                        {
                            if (uiImage02.localPosition.y > -36)
                            {
                                uiImage02.localPosition += new Vector3(0, -moveDistance, 0);
                                select_category++;
                            }
                        }

                        if (Input.GetKeyDown(KeyCode.Z))
                        {
                            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                            if (select_category == 0)
                            {
                                isInputBlocked = true;
                                Load("Pokemon_StateUIScene");
                            }

                            else if (select_category == 1)
                            {
                                Managers.Data.PlayerInfo.pokemonUIState = PokemonUIState.Switch;

                                if (spIndex == 0)
                                {
                                    uiImage04.localPosition = new Vector3(uiImage04.localPosition.x, uiImage04.localPosition.y - moveDistance, 0);
                                    spIndex_switch = 1;
                                }

                                uiImage04.gameObject.SetActive(true);

                                Pokemons[spIndex_switch].transform.localPosition += new Vector3(8, 0, 0);
                                Pokemon_Select.gameObject.SetActive(!Pokemon_Select.gameObject.activeSelf);
                            }

                            else if (select_category == 2)
                            {
                                Load("Pokemon_MoveUIScene");
                                isInputBlocked = true;
                            }

                            else if (select_category == 3)
                            {
                                Pokemon_Select.gameObject.SetActive(!Pokemon_Select.gameObject.activeSelf);
                                Pokemon_Select_Item.gameObject.SetActive(!Pokemon_Select.gameObject.activeSelf);
                            }

                            else if (select_category == 4)
                            {
                                Managers.Data.PlayerInfo.selectedMonSerialNum = 0;
                                Pokemon_Select.gameObject.SetActive(!Pokemon_Select.gameObject.activeSelf);
                                uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[0];

                            }
                        }
                    }

                    // 포켓몬을 선택 후 아이템 선택 했을 경우
                    else if (Pokemon_Select_Item.gameObject.activeSelf)
                    {
                        if (Input.GetKeyDown(KeyCode.UpArrow))
                        {
                            if (uiImage03.localPosition.y < 5)
                            {
                                uiImage03.localPosition += new Vector3(0, moveDistance, 0);
                                select_item_category--;
                            }
                        }

                        if (Input.GetKeyDown(KeyCode.DownArrow))
                        {
                            if (uiImage03.localPosition.y > -11)
                            {
                                uiImage03.localPosition += new Vector3(0, -moveDistance, 0);
                                select_item_category++;
                            }
                        }

                        if (Input.GetKeyDown(KeyCode.Z))
                        {
                            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                            if (select_item_category == 0)
                            {
                                var monster = new MonBase();
                                monster.SetMonster(Managers.Data.PlayerInfo.selectedMonSerialNum);

                                if (monster.itemID == ItemId.None)
                                {
                                    Managers.Data.PlayerInfo.backPackUIState = BackPackUIState.PokemonGive;
                                    Load("Backpack_UIScene");
                                    isInputBlocked = true;
                                }

                                else
                                {
                                    MainText.text = "Already has Item";
                                }

                            }

                            else if (select_item_category == 1)
                            {

                                TakeItem(Managers.Data.PlayerInfo.selectedMonSerialNum);
                                Pokemon_Select_Item.gameObject.SetActive(false);
                                uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[0];
                            }
                        }

                        if (Input.GetKeyDown(KeyCode.Escape))
                        {
                            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                            Pokemon_Select_Item.gameObject.SetActive(false);
                            uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[0];
                        }
                    }

                    else
                    {
                        if (Input.GetKeyDown(KeyCode.UpArrow))
                        {
                            if (uiImage01.localPosition.y < 60)
                            {
                                if (spIndex > 0)
                                {
                                    if (spIndex > 5)
                                    {
                                        if (pokemon_count < 6 && spIndex == 6)
                                        {
                                            spIndex = pokemon_count - 1;

                                            Pokemons[spIndex].transform.localPosition += new Vector3(8, 0, 0);

                                            uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 60 - (16 * spIndex), 0);
                                        }

                                        else
                                        {
                                            Pokemons[spIndex - 1].transform.localPosition += new Vector3(8, 0, 0);
                                            spIndex--;

                                            uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                        }
                                    }

                                    else
                                    {
                                        Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                        Pokemons[spIndex - 1].transform.localPosition += new Vector3(8, 0, 0);
                                        spIndex--;

                                        uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                    }
                                }

                            }
                        }

                        if (Input.GetKeyDown(KeyCode.DownArrow))
                        {
                            if (uiImage01.localPosition.y > -36)
                            {
                                if (spIndex < 5)
                                {
                                    if (pokemon_count < 6 && spIndex == pokemon_count - 1)
                                    {
                                        Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                        spIndex = 6;

                                        uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, -36, 0);
                                    }

                                    else
                                    {
                                        Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                        Pokemons[spIndex + 1].transform.localPosition += new Vector3(8, 0, 0);
                                        spIndex++;

                                        uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                    }

                                }

                                else if (spIndex == 5)
                                {
                                    Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                    spIndex++;

                                    uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                }
                            }
                        }

                        if (Input.GetKeyDown(KeyCode.Z))
                        {
                            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");

                            if (spIndex > 5)
                            {
                                MenuManager.isInputBlocked = false;
                                Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_SelectUIScene");
                                SceneManager.UnloadSceneAsync(sceneToUnload);
                            }
                            else
                            {
                                Managers.Data.PlayerInfo.selectedMonSerialNum = Managers.Data.PlayerInfo.pokemonListTest[spIndex];
                                Pokemon_Select.gameObject.SetActive(!Pokemon_Select.gameObject.activeSelf);
                                uiImage02.localPosition = new Vector3(uiImage02.localPosition.x, 28, 0);
                                select_category = 0;
                                uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[1];

                            }
                        }

                        MainText.text = "Choose a POKeMON.";
                    }

                }
                break;
            case PokemonUIState.BackPack_Use:
                {
                    if (Input.GetKeyDown(KeyCode.UpArrow))
                    {
                        if (uiImage01.localPosition.y < 60)
                        {
                            if (spIndex > 0)
                            {
                                if (spIndex > 5)
                                {
                                    if (Managers.Data.PlayerInfo.pokemonListTest.Count < 6 && spIndex == 6)
                                    {
                                        spIndex = Managers.Data.PlayerInfo.pokemonListTest.Count - 1;
                                        Debug.Log(spIndex);

                                        Pokemons[spIndex].transform.localPosition += new Vector3(8, 0, 0);

                                        uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 60 - (16 * spIndex), 0);
                                    }

                                    else
                                    {
                                        Pokemons[spIndex - 1].transform.localPosition += new Vector3(8, 0, 0);
                                        spIndex--;

                                        uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                    }
                                }

                                else
                                {
                                    Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                    Pokemons[spIndex - 1].transform.localPosition += new Vector3(8, 0, 0);
                                    spIndex--;

                                    uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                }
                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.DownArrow))
                    {
                        if (uiImage01.localPosition.y > -36)
                        {
                            if (spIndex < 5)
                            {
                                if (pokemon_count < 6 && spIndex == Managers.Data.PlayerInfo.pokemonListTest.Count - 1)
                                {
                                    Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                    spIndex = 6;

                                    uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, -36, 0);
                                }

                                else
                                {
                                    Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                    Pokemons[spIndex + 1].transform.localPosition += new Vector3(8, 0, 0);
                                    spIndex++;

                                    uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                }

                            }

                            else if (spIndex == 5)
                            {
                                Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                spIndex++;

                                uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.Z))
                    {
                        Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                        if (spIndex > 5)
                        {
                            Managers.Data.PlayerInfo.selectedItem = null;
                            Backpack_UIManager.isInputBlocked = false;
                            Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_SelectUIScene");
                            SceneManager.UnloadSceneAsync(sceneToUnload);
                        }

                        else
                        {
                            Managers.Data.PlayerInfo.selectedMonSerialNum = Managers.Data.PlayerInfo.pokemonListTest[spIndex];

                            var innerList = Managers.Data.PlayerInfo.itemList[0];

                            for (int i = 0; i < innerList.Count; i++)
                            {
                                if (innerList[i].Equals(Managers.Data.PlayerInfo.selectedItem))
                                {
                                    RestoreHP(Managers.Data.PlayerInfo.selectedItem.value, Managers.Data.PlayerInfo.selectedMonSerialNum);

                                    MainText.text = "POKEMON has Restored";

                                    break;
                                }

                                else if (i == innerList.Count - 1)
                                {
                                    MainText.text = "You Can't Use This";
                                }
                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.X))
                    {
                        Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                        Managers.Data.PlayerInfo.selectedItem = null;
                        Backpack_UIManager.isInputBlocked = false;
                        Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_SelectUIScene");
                        SceneManager.UnloadSceneAsync(sceneToUnload);
                    }
                }
                break;
            case PokemonUIState.BackPack_Give:
                {
                    if (Input.GetKeyDown(KeyCode.UpArrow))
                    {
                        if (uiImage01.localPosition.y < 60)
                        {
                            if (spIndex > 0)
                            {
                                if (spIndex > 5)
                                {
                                    if (pokemon_count < 6 && spIndex == 6)
                                    {
                                        spIndex = pokemon_count - 1;
                                        Pokemons[spIndex].transform.localPosition += new Vector3(8, 0, 0);

                                        uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 60 - (16 * spIndex), 0);
                                    }

                                    else
                                    {
                                        Pokemons[spIndex - 1].transform.localPosition += new Vector3(8, 0, 0);
                                        spIndex--;

                                        uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                    }
                                }

                                else
                                {
                                    Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                    Pokemons[spIndex - 1].transform.localPosition += new Vector3(8, 0, 0);
                                    spIndex--;

                                    uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                }
                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.DownArrow))
                    {
                        if (uiImage01.localPosition.y > -36)
                        {
                            if (spIndex < 5)
                            {
                                if (pokemon_count < 6 && spIndex == Managers.Data.PlayerInfo.pokemonListTest.Count - 1)
                                {
                                    Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                    spIndex = 6;

                                    uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, -36, 0);
                                }

                                else
                                {
                                    Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                    Pokemons[spIndex + 1].transform.localPosition += new Vector3(8, 0, 0);
                                    spIndex++;

                                    uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                }

                            }

                            else if (spIndex == 5)
                            {
                                Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                spIndex++;

                                uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.Z))
                    {
                        Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                        if (spIndex > 5)
                        {
                            Managers.Data.PlayerInfo.selectedItem = null;
                            Backpack_UIManager.isInputBlocked = false;
                            Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_SelectUIScene");
                            SceneManager.UnloadSceneAsync(sceneToUnload);
                        }
                        else
                        {
                            Managers.Data.PlayerInfo.selectedMonSerialNum = Managers.Data.PlayerInfo.pokemonListTest[spIndex];

                            GiveItem(Managers.Data.PlayerInfo.selectedItem, Managers.Data.PlayerInfo.selectedMonSerialNum);
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.X))
                    {
                        Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                        Managers.Data.PlayerInfo.selectedItem = null;
                        Backpack_UIManager.isInputBlocked = false;
                        Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_SelectUIScene");
                        SceneManager.UnloadSceneAsync(sceneToUnload);
                    }
                }
                break;
            case PokemonUIState.BackPack_Use_TM:
                    {
                    if (Input.GetKeyDown(KeyCode.UpArrow))
                    {
                        if (uiImage01.localPosition.y < 60)
                        {
                            if (spIndex > 0)
                            {
                                if (spIndex > 5)
                                {
                                    if (pokemon_count < 6 && spIndex == 6)
                                    {
                                        spIndex = Managers.Data.PlayerInfo.pokemonListTest.Count - 1;
                                        Debug.Log(spIndex);

                                        Pokemons[spIndex].transform.localPosition += new Vector3(8, 0, 0);

                                        uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 60 - (16 * spIndex), 0);
                                    }

                                    else
                                    {
                                        Pokemons[spIndex - 1].transform.localPosition += new Vector3(8, 0, 0);
                                        spIndex--;

                                        uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                    }
                                }

                                else
                                {
                                    Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                    Pokemons[spIndex - 1].transform.localPosition += new Vector3(8, 0, 0);
                                    spIndex--;

                                    uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                }
                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.DownArrow))
                    {
                        if (uiImage01.localPosition.y > -36)
                        {
                            if (spIndex < 5)
                            {
                                if (Managers.Data.PlayerInfo.pokemonListTest.Count < 6 && spIndex == pokemon_count - 1)
                                {
                                    Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                    spIndex = 6;

                                    uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, -36, 0);
                                }

                                else
                                {
                                    Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                    Pokemons[spIndex + 1].transform.localPosition += new Vector3(8, 0, 0);
                                    spIndex++;

                                    uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                }

                            }

                            else if (spIndex == 5)
                            {
                                Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                spIndex++;

                                uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.Z))
                    {
                        Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                        if (spIndex > 5)
                        {
                            Managers.Data.PlayerInfo.selectedItem = null;
                            Backpack_UIManager.isInputBlocked = false;
                            Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_SelectUIScene");
                            SceneManager.UnloadSceneAsync(sceneToUnload);
                        }
                        else
                        {
                            Managers.Data.PlayerInfo.selectedMonSerialNum = Managers.Data.PlayerInfo.pokemonListTest[spIndex];

                            var innerList = Managers.Data.PlayerInfo.itemList[3];

                            for (int i = 0; i < innerList.Count; i++)
                            {
                                if (innerList[i].Equals(Managers.Data.PlayerInfo.selectedItem))
                                {
                                    UsingTMItem(Managers.Data.PlayerInfo.selectedItem, Managers.Data.PlayerInfo.selectedMonSerialNum);
                                    break;
                                }

                                else if (i == innerList.Count - 1)
                                {
                                    MainText.text = "You Can't Use This";
                                }
                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.X))
                    {
                        Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                        Managers.Data.PlayerInfo.selectedItem = null;
                        Backpack_UIManager.isInputBlocked = false;
                        Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_SelectUIScene");
                        SceneManager.UnloadSceneAsync(sceneToUnload);
                    }
                }
                break;
            case PokemonUIState.BackPack_Give_TM:
                {
                    if (Input.GetKeyDown(KeyCode.UpArrow))
                    {
                        if (uiImage01.localPosition.y < 60)
                        {
                            if (spIndex > 0)
                            {
                                if (spIndex > 5)
                                {
                                    if (pokemon_count < 6 && spIndex == 6)
                                    {
                                        spIndex = pokemon_count - 1;
                                        Debug.Log(spIndex);

                                        Pokemons[spIndex].transform.localPosition += new Vector3(8, 0, 0);

                                        uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 60 - (16 * spIndex), 0);
                                    }

                                    else
                                    {
                                        Pokemons[spIndex - 1].transform.localPosition += new Vector3(8, 0, 0);
                                        spIndex--;

                                        uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                    }
                                }

                                else
                                {
                                    Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                    Pokemons[spIndex - 1].transform.localPosition += new Vector3(8, 0, 0);
                                    spIndex--;

                                    uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                }
                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.DownArrow))
                    {
                        if (uiImage01.localPosition.y > -36)
                        {
                            if (spIndex < 5)
                            {
                                if (pokemon_count < 6 && spIndex == Managers.Data.PlayerInfo.pokemonListTest.Count - 1)
                                {
                                    Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                    spIndex = 6;

                                    uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, -36, 0);
                                }

                                else
                                {
                                    Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                    Pokemons[spIndex + 1].transform.localPosition += new Vector3(8, 0, 0);
                                    spIndex++;

                                    uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                }

                            }

                            else if (spIndex == 5)
                            {
                                Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                spIndex++;

                                uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.Z))
                    {
                        Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                        if (spIndex > 5)
                        {
                            Managers.Data.PlayerInfo.selectedItem = null;
                            Backpack_UIManager.isInputBlocked = false;
                            Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_SelectUIScene");
                            SceneManager.UnloadSceneAsync(sceneToUnload);
                        }
                        else
                        {
                            Managers.Data.PlayerInfo.selectedMonSerialNum = Managers.Data.PlayerInfo.pokemonListTest[spIndex];

                            GiveItem(Managers.Data.PlayerInfo.selectedItem, Managers.Data.PlayerInfo.selectedMonSerialNum);
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.X))
                    {
                        Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                        Managers.Data.PlayerInfo.selectedItem = null;
                        Backpack_UIManager.isInputBlocked = false;
                        Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_SelectUIScene");
                        SceneManager.UnloadSceneAsync(sceneToUnload);
                    }
                }
                break;
            case PokemonUIState.Switch:
                {
                    if (Input.GetKeyDown(KeyCode.UpArrow))
                    {
                        if (uiImage04.localPosition.y < 60)
                        {
                            if (spIndex_switch > 0)
                            {
                                if (spIndex_switch > 5)
                                {
                                    if (pokemon_count < 6 && spIndex_switch == 6)
                                    {
                                        spIndex_switch = pokemon_count - 1;
                                        if (spIndex_switch == spIndex)
                                            spIndex_switch--; // spIndex 건너뛰기
                                        Debug.Log(spIndex_switch);

                                        Pokemons[spIndex_switch].transform.localPosition += new Vector3(8, 0, 0);

                                        uiImage04.localPosition = new Vector3(uiImage04.localPosition.x, 60 - (16 * spIndex_switch), 0);
                                    }
                                    else
                                    {
                                        if (spIndex_switch - 1 == spIndex)
                                        {
                                            Pokemons[spIndex_switch - 2].transform.localPosition += new Vector3(8, 0, 0);
                                            spIndex_switch = spIndex_switch - 2; // spIndex 건너뛰기

                                            uiImage04.localPosition += new Vector3(0, moveDistance * 2, 0);
                                        }
                                        else
                                        {
                                            Pokemons[spIndex_switch - 1].transform.localPosition += new Vector3(8, 0, 0);
                                            spIndex_switch--;

                                            uiImage04.localPosition += new Vector3(0, moveDistance, 0);
                                        }
                                    }
                                }
                                else
                                {
                                    if (spIndex_switch - 1 == spIndex)
                                    {
                                        if (spIndex != 0)
                                        {
                                            Pokemons[spIndex_switch].transform.localPosition += new Vector3(-8, 0, 0);
                                            Pokemons[spIndex_switch - 2].transform.localPosition += new Vector3(8, 0, 0);
                                            spIndex_switch = spIndex_switch - 2; // spIndex 건너뛰기

                                            uiImage04.localPosition += new Vector3(0, moveDistance * 2, 0);
                                        }
                                    }
                                    else
                                    {
                                        Pokemons[spIndex_switch].transform.localPosition += new Vector3(-8, 0, 0);
                                        Pokemons[spIndex_switch - 1].transform.localPosition += new Vector3(8, 0, 0);
                                        spIndex_switch--;

                                        uiImage04.localPosition += new Vector3(0, moveDistance, 0);
                                    }
                                }
                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.DownArrow))
                    {
                        if (uiImage04.localPosition.y > -36)
                        {
                            if (spIndex_switch < 6)
                            {
                                if (pokemon_count < 6)
                                {
                                    if (spIndex_switch + 1 == spIndex)
                                    {
                                        if (spIndex_switch + 1 == pokemon_count - 1)
                                        {
                                            Pokemons[spIndex_switch].transform.localPosition += new Vector3(-8, 0, 0);
                                            spIndex_switch = 6;
                                            uiImage04.localPosition = new Vector3(uiImage04.localPosition.x, -36, 0);
                                        }
                                        else
                                        {
                                            Pokemons[spIndex_switch].transform.localPosition += new Vector3(-8, 0, 0);
                                            Pokemons[spIndex_switch + 2].transform.localPosition += new Vector3(8, 0, 0);
                                            spIndex_switch = spIndex_switch + 2; // spIndex 건너뛰기

                                            uiImage04.localPosition += new Vector3(0, -moveDistance * 2, 0);
                                        }
                                    }
                                    else
                                    {
                                        if (spIndex_switch == pokemon_count - 1)
                                        {
                                            Pokemons[spIndex_switch].transform.localPosition += new Vector3(-8, 0, 0);
                                            spIndex_switch = 6;
                                            uiImage04.localPosition = new Vector3(uiImage04.localPosition.x, -36, 0);
                                        }

                                        Pokemons[spIndex_switch].transform.localPosition += new Vector3(-8, 0, 0);
                                        Pokemons[spIndex_switch + 1].transform.localPosition += new Vector3(8, 0, 0);
                                        spIndex_switch++;

                                        uiImage04.localPosition += new Vector3(0, -moveDistance, 0);
                                    }
                                }
                                else
                                {
                                    if (spIndex_switch + 1 == spIndex)
                                    {
                                        if (spIndex == 5)
                                        {
                                            Pokemons[spIndex_switch].transform.localPosition += new Vector3(-8, 0, 0);
                                            spIndex_switch = 6;
                                            uiImage04.localPosition = new Vector3(uiImage04.localPosition.x, -36, 0);
                                        }

                                        else
                                        {
                                            Pokemons[spIndex_switch].transform.localPosition += new Vector3(-8, 0, 0);
                                            Pokemons[spIndex_switch + 2].transform.localPosition += new Vector3(8, 0, 0);
                                            spIndex_switch = spIndex_switch + 2; // spIndex 건너뛰기

                                            uiImage04.localPosition += new Vector3(0, -moveDistance * 2, 0);
                                        }
                                    }

                                    else
                                    {
                                        Pokemons[spIndex_switch].transform.localPosition += new Vector3(-8, 0, 0);
                                        Pokemons[spIndex_switch + 1].transform.localPosition += new Vector3(8, 0, 0);
                                        spIndex_switch++;

                                        uiImage04.localPosition += new Vector3(0, -moveDistance, 0);
                                    }
                                }
                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.Z))
                    {
                        Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                        if (spIndex_switch > 5)
                        {
                            Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_SelectUIScene");
                            SceneManager.UnloadSceneAsync(sceneToUnload);
                        }
                        else
                        {
                            Managers.Data.PlayerInfo.switchMonSerialNum = Managers.Data.PlayerInfo.pokemonListTest[spIndex_switch];
                            var temp = Managers.Data.PlayerInfo.switchMonSerialNum;

                            Managers.Data.PlayerInfo.pokemonListTest[spIndex_switch] = Managers.Data.PlayerInfo.pokemonListTest[spIndex];
                            Managers.Data.PlayerInfo.pokemonListTest[spIndex] = temp;

                            SceneUpdate();

                            uiImage04.gameObject.SetActive(false);
                            uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[0];
                            Pokemons[spIndex_switch].transform.localPosition += new Vector3(-8, 0, 0);

                            Managers.Data.PlayerInfo.switchMonSerialNum = 0;
                            Managers.Data.PlayerInfo.selectedMonSerialNum= 0;
                            Managers.Data.PlayerInfo.pokemonUIState = PokemonUIState.Pokemon;

                        }
                    }

                    if (Input.GetKeyDown(KeyCode.X))
                    {
                        Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                        uiImage04.gameObject.SetActive(false);
                        uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[0];
                        Pokemons[spIndex_switch].transform.localPosition += new Vector3(-8, 0, 0);

                        Managers.Data.PlayerInfo.switchMonSerialNum = 0;
                        Managers.Data.PlayerInfo.selectedMonSerialNum = 0;
                        Managers.Data.PlayerInfo.pokemonUIState = PokemonUIState.Pokemon;
                    }
                }
                break;
            case PokemonUIState.InBattle_ItemUse:
                {
                    if (Input.GetKeyDown(KeyCode.UpArrow))
                    {
                        if (uiImage01.localPosition.y < 60)
                        {
                            if (spIndex > 0)
                            {
                                if (spIndex > 5)
                                {
                                    if (pokemon_count < 6 && spIndex == 6)
                                    {
                                        spIndex = pokemon_count - 1;
                                        Debug.Log(spIndex);

                                        Pokemons[spIndex].transform.localPosition += new Vector3(8, 0, 0);

                                        uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 60 - (16 * spIndex), 0);
                                    }

                                    else
                                    {
                                        Pokemons[spIndex - 1].transform.localPosition += new Vector3(8, 0, 0);
                                        spIndex--;

                                        uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                    }
                                }

                                else
                                {
                                    Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                    Pokemons[spIndex - 1].transform.localPosition += new Vector3(8, 0, 0);
                                    spIndex--;

                                    uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                }
                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.DownArrow))
                    {
                        if (uiImage01.localPosition.y > -36)
                        {
                            if (spIndex < 5)
                            {
                                if (pokemon_count < 6 && spIndex == pokemon_count - 1)
                                {
                                    Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                    spIndex = 6;

                                    uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, -36, 0);
                                }

                                else
                                {
                                    Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                    Pokemons[spIndex + 1].transform.localPosition += new Vector3(8, 0, 0);
                                    spIndex++;

                                    uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                }

                            }

                            else if (spIndex == 5)
                            {
                                Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                spIndex++;

                                uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                            }
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.Z))
                    {
                        Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                        if (isAllDone)
                        {
                            Scene sceneToUnload2 = SceneManager.GetSceneByName("Backpack_UIScene");
                            SceneManager.UnloadSceneAsync(sceneToUnload2);
                            Scene sceneToUnload1 = SceneManager.GetSceneByName("Pokemon_SelectUIScene");
                            SceneManager.UnloadSceneAsync(sceneToUnload1);
                        }

                        else
                        {
                            if (spIndex > 5)
                            {
                                Managers.Data.PlayerInfo.selectedItem = null;
                                Backpack_UIManager.isInputBlocked = false;
                                Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_SelectUIScene");

                                SceneManager.UnloadSceneAsync(sceneToUnload);
                            }

                            else
                            {
                                Managers.Data.PlayerInfo.selectedMonSerialNum = Managers.Data.PlayerInfo.pokemonListTest[spIndex];

                                var innerList = Managers.Data.PlayerInfo.itemList[0];

                                for (int i = 0; i < innerList.Count; i++)
                                {
                                    if (innerList[i].Equals(Managers.Data.PlayerInfo.selectedItem))
                                    {
                                        
                                        RestoreHP(Managers.Data.PlayerInfo.selectedItem.value, Managers.Data.PlayerInfo.selectedMonSerialNum);

                                        MainText.text = "POKEMON has Restored";

                                        UsedItemId = Managers.Data.PlayerInfo.selectedItem.itemId;
                                        break;
                                    }

                                    else if (i == innerList.Count - 1)
                                    {
                                        MainText.text = "You Can't Use This";
                                    }
                                }
                            }
                        }

                    }

                    if (Input.GetKeyDown(KeyCode.X))
                    {
                        Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                        Managers.Data.PlayerInfo.selectedItem = null;
                        Backpack_UIManager.isInputBlocked = false;
                        Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_SelectUIScene");

                        SceneManager.UnloadSceneAsync(sceneToUnload);
                    }
                }
                break;
            case PokemonUIState.InBattle_ChangePokemon:
                {
                    // 포켓몬을 선택 했을 경우
                    if (Pokemon_Change.gameObject.activeSelf)
                    {
                        if (Input.GetKeyDown(KeyCode.UpArrow))
                        {
                            if (uiImage05.localPosition.y < 9)
                            {
                                uiImage05.localPosition += new Vector3(0, moveDistance, 0);
                                change_index--;
                            }
                        }

                        if (Input.GetKeyDown(KeyCode.DownArrow))
                        {
                            if (uiImage05.localPosition.y > -7)
                            {
                                uiImage05.localPosition += new Vector3(0, -moveDistance, 0);
                                change_index++;
                            }
                        }

                        if (Input.GetKeyDown(KeyCode.Z))
                        {
                            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                            if (change_index == 0)
                            {
                                result_serialNum = Managers.Data.PlayerInfo.selectedMonSerialNum;

                                Debug.Log(result_serialNum);

                                Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_SelectUIScene");

                                SceneManager.UnloadSceneAsync(sceneToUnload);
                            }

                            else if (change_index == 1)
                            {
                                Managers.Data.PlayerInfo.selectedMonSerialNum = 0;

                                Pokemon_Change.gameObject.SetActive(false);

                                uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[0];
                            }
                        }
                        if (Input.GetKeyDown(KeyCode.X))
                        {
                            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                            if (Managers.Data.poketmonData[Managers.Data.PlayerInfo.selectedMonSerialNum].isDown == false)
                            {
                                Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_SelectUIScene");

                                SceneManager.UnloadSceneAsync(sceneToUnload);
                            }
                        }
                    }

                    else
                    {
                        if (Input.GetKeyDown(KeyCode.UpArrow))
                        {
                            if (uiImage01.localPosition.y < 60)
                            {
                                if (spIndex > 0)
                                {
                                    if (spIndex > 5)
                                    {
                                        if (pokemon_count < 6 && spIndex == 6)
                                        {
                                            spIndex = pokemon_count - 1;
                                            Debug.Log(spIndex);

                                            Pokemons[spIndex].transform.localPosition += new Vector3(8, 0, 0);

                                            uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 60 - (16 * spIndex), 0);
                                        }

                                        else
                                        {
                                            Pokemons[spIndex - 1].transform.localPosition += new Vector3(8, 0, 0);
                                            spIndex--;

                                            uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                        }
                                    }

                                    else
                                    {
                                        Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                        Pokemons[spIndex - 1].transform.localPosition += new Vector3(8, 0, 0);
                                        spIndex--;

                                        uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                    }
                                }
                            }
                        }

                        if (Input.GetKeyDown(KeyCode.DownArrow))
                        {
                            if (uiImage01.localPosition.y > -36)
                            {
                                if (spIndex < 5)
                                {
                                    if (pokemon_count < 6 && spIndex == pokemon_count - 1)
                                    {
                                        Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                        spIndex = 6;

                                        uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, -36, 0);
                                    }

                                    else
                                    {
                                        Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                        Pokemons[spIndex + 1].transform.localPosition += new Vector3(8, 0, 0);
                                        spIndex++;

                                        uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                    }

                                }

                                else if (spIndex == 5)
                                {
                                    Pokemons[spIndex].transform.localPosition += new Vector3(-8, 0, 0);
                                    spIndex++;

                                    uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                }
                            }
                        }

                        if (Input.GetKeyDown(KeyCode.Z))
                        {
                            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                            if (spIndex > 5)
                            {
                                Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_SelectUIScene");
                                SceneManager.UnloadSceneAsync(sceneToUnload);
                            }
                            else
                            {
                                Managers.Data.PlayerInfo.selectedMonSerialNum = Managers.Data.PlayerInfo.pokemonListTest[spIndex];
                                if(Managers.Data.poketmonData[Managers.Data.PlayerInfo.selectedMonSerialNum].isDown || Managers.Data.PlayerInfo.selectedMonSerialNum.Equals(BattleManager.playerMonsterSerial))
                                {
                                    MainText.text = "You can't choose this";
                                }
                                
                                else
                                {
                                    Pokemon_Change.gameObject.SetActive(true);
                                    uiImage05.localPosition = new Vector3(uiImage05.localPosition.x, 9, 0);
                                    change_index = 0;
                                    uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[1];

                                }
                            }
                        }

                        if (Input.GetKeyDown(KeyCode.X))
                        {                            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                            if(Managers.Data.poketmonData[BattleManager.playerMonsterSerial].isDown == false)
                            {
                                Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_SelectUIScene");

                                SceneManager.UnloadSceneAsync(sceneToUnload);
                            }
                        }

                        MainText.text = "Choose a POKeMON.";
                    }

                }
                break;
            case PokemonUIState.ETC:
                break;
        }

        //슬라이드 값에 따라 fill 스프라이트 변경
        for (int i = 0; i < sliders.Length; i++)
        {
            int index = i;
            OnSliderValueChanged(index);
        }

    }

    // 특정 슬라이더의 값이 변경되었을 때 호출되는 함수
    void OnSliderValueChanged(int sliderIndex)
    {
        // 슬라이더의 value 값을 0~1 범위로 받음
        float value = sliders[sliderIndex].value;

        // 0~1 사이의 슬라이더 값을 0~2 범위로 변환하여 인덱스로 사용
        int spriteIndex = Mathf.FloorToInt(value * 5);

        // 해당 슬라이더의 fill 이미지의 스프라이트를 변경
        fillImages[sliderIndex].sprite = sprites[spriteIndex];
    }

    public void Load(string sceneName)
    {
        //코루틴 함수
        StartCoroutine(SceneChanger(sceneName));

    }

    IEnumerator SceneChanger(string sceneName)
    {
        yield return new WaitForSecondsRealtime(0.2f);

        SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
    }

    public void SceneUpdate()
    {
        for (int i = 0; i < 6; i++)
        {
            Pokemons[i].gameObject.SetActive(false);
            Pokemons_item[i].gameObject.SetActive(false);
            Pokemons_Name[i].text = "";
            Pokemons_CurrHP[i].text = "";
            Pokemons_MaxHP[i].text = "";
            Pokemons_LV[i].text = "";
            Pokemons_LVText[i].gameObject.SetActive(false);
            Pokemons_slash[i].gameObject.SetActive(false);
            Pokemon_DownText[i].gameObject.SetActive(false);
            sliders[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < Managers.Data.PlayerInfo.pokemonListTest.Count; i++)
        {
            if (Managers.Data.PlayerInfo.pokemonListTest[i] != -1)
            {
                Pokemons[i].gameObject.SetActive(true);
                MonBase monsterBase = new MonBase();
                monsterBase.SetMonster(Managers.Data.PlayerInfo.pokemonListTest[i], (PokemonId)(Managers.Data.PlayerInfo.pokemonListTest[i]));

                if (monsterBase.itemID != ItemId.None)
                {
                    Pokemons_item[i].gameObject.SetActive(true);
                    Pokemons_item[i].sprite = itemBoxes[0];
                }

                if (monsterBase.isDown)
                {
                    Pokemon_DownText[i].gameObject.SetActive(true);
                }

                Pokemons[i].runtimeAnimatorController = PokemonIcons[IconDisplayerManager.IconAnimation(monsterBase.monID)];
                Pokemons_Name[i].text = monsterBase.monName;
                Pokemons_CurrHP[i].text = monsterBase.hpCurrent.ToString();
                Pokemons_MaxHP[i].text = monsterBase.statResult[(int)StatType.HP].ToString();
                Pokemons_LV[i].text = monsterBase.lv.ToString();
                Pokemons_LVText[i].gameObject.SetActive(true);
                Pokemons_slash[i].gameObject.SetActive(true);
                sliders[i].gameObject.SetActive(true);
                sliders[i].value = (float)(monsterBase.hpCurrent) / (float)(monsterBase.statResult[(int)StatType.HP]);
            }
        }

    }


    public void GiveItem(PossessionItemData item, int selectedSerial)
    {
        MonBase selectedMonster = new MonBase();
        selectedMonster.SetMonster(selectedSerial);

        // 몬스터가 아이템을 가지고 있지 않은 경우에만 아이템을 줄 수 있음
        if (selectedMonster.itemID == ItemId.None)
        {
            // 아이템을 몬스터에 할당
            selectedMonster.itemID = item.itemId;

            // 아이템을 인벤토리에서 제거
            bool itemRemoved = false;  // 아이템 제거가 성공했는지 확인용 변수

            // 포션, 볼, 키, TM 아이템들을 탐색하고 제거
            for (int i = 0; i < Managers.Data.PlayerInfo.itemList.Count; i++)
            {
                var innerList = Managers.Data.PlayerInfo.itemList[i];

                if (innerList != null)
                {
                    for (int j = 0; j < innerList.Count; j++)
                    {
                        var removeItem = innerList[j];

                        if (removeItem != null)  // item이 null이 아닌지 체크
                        {
                            if(removeItem.Equals(item))
                            {
                                innerList.RemoveAt(j);
                                itemRemoved = true;
                                break;
                            }
                        }
                    }
                }

                // 아이템을 제거했다면 더 이상 탐색하지 않음
                if (itemRemoved)
                    break;
            }

            if (itemRemoved)
            {
                // 아이템 제거 후 UI 장면을 로드
                selectedMonster.SaveData(selectedSerial);
                Managers.Data.PlayerInfo.selectedItem = null;
                Backpack_UIManager.isInputBlocked = false;
                Scene sceneToUnload = SceneManager.GetSceneByName("Pokemon_SelectUIScene");
                SceneManager.UnloadSceneAsync(sceneToUnload);
            }
            else
            {
                Debug.Log("Item could not be removed from inventory.");
            }
        }
        else
        {
            MainText.text = "Already has Item";
        }
    }

    public void TakeItem(int selectedMonsterSerial)
    {
        bool isExist = false;
        MonBase selectedMonster = new MonBase();
        selectedMonster.SetMonster(selectedMonsterSerial);

        ItemId itemId = selectedMonster.itemID;

        if (Managers.Data.portionItemData.ContainsKey(itemId))
        {
            PortionItemData potion = Managers.Data.portionItemData[itemId];

            var innerList = Managers.Data.PlayerInfo.itemList[0];

            for (int i = 0; i < innerList.Count; i++)
            {
                if (innerList[i].itemId.Equals(itemId))
                {
                    innerList[i].count++;
                    isExist = true;
                }
            }

            if(isExist == false)
            {
                PossessionItemData itemPosion = new PossessionItemData()
                {
                    itemName = potion.itemName,
                    itemDescription = potion.command,
                    itemId = potion.itemId,
                    value = potion.value,
                    skillId = SkillId.None,
                    catchrate = -1,
                    count = 1,
                    isVisionMachine = false,
                    sell = potion.sell,
                    resell = potion.resell
                };

                Managers.Data.PlayerInfo.itemList[0].Add(itemPosion);
            }
        }

        else if (Managers.Data.monsterBallItemData.ContainsKey(itemId))
        {
            MonsterBallData monsterBall = Managers.Data.monsterBallItemData[itemId];

            var innerList = Managers.Data.PlayerInfo.itemList[1];

            for (int i = 0; i < innerList.Count; i++)
            {
                if (innerList[i].itemId.Equals(itemId))
                {
                    innerList[i].count++;
                    isExist = true;
                }
            }

            if (isExist == false)
            {
                PossessionItemData itemBall = new PossessionItemData()
                {
                    itemName = monsterBall.itemName,
                    itemDescription = monsterBall.command,
                    itemId = monsterBall.itemId,
                    value = -1,
                    skillId = SkillId.None,
                    catchrate = monsterBall.catchRate,
                    count = 1,
                    isVisionMachine = false,
                    sell = monsterBall.sell,
                    resell = monsterBall.resell
                };

                Managers.Data.PlayerInfo.itemList[1].Add(itemBall);
            }
        }

        else if (Managers.Data.importantObjectItemData.ContainsKey(itemId))
        {
            ImportantObjectData importantObjectData = Managers.Data.importantObjectItemData[itemId];

            var innerList = Managers.Data.PlayerInfo.itemList[2];

            for (int i = 0; i < innerList.Count; i++)
            {
                if (innerList[i].itemId.Equals(itemId))
                {
                    innerList[i].count++;
                    isExist = true;
                }
            }

            if (isExist == false)
            {
                PossessionItemData itemImportant = new PossessionItemData()
                {
                    itemName = importantObjectData.itemName,
                    itemDescription = importantObjectData.command,
                    itemId = importantObjectData.itemId,
                    value = -1,
                    skillId = SkillId.None,
                    catchrate = -1,
                    count = 1,
                    isVisionMachine = false,
                    sell = -1,
                    resell = -1
                };

                Managers.Data.PlayerInfo.itemList[2].Add(itemImportant);
            }
        }

        else if (Managers.Data.skillMachineItemData.ContainsKey(itemId))
        {
            SkillMachineData skillMachine = Managers.Data.skillMachineItemData[itemId];

            var innerList = Managers.Data.PlayerInfo.itemList[2];

            for (int i = 0; i < innerList.Count; i++)
            {
                if (innerList[i].itemId.Equals(itemId))
                {
                    innerList[i].count++;
                    isExist = true;
                }
            }

            if (isExist == false)
            {
                PossessionItemData itemTM = new PossessionItemData()
                {
                    itemName = skillMachine.itemName,
                    itemDescription = skillMachine.command,
                    itemId = skillMachine.itemId,
                    value = -1,
                    skillId = skillMachine.skillId,
                    catchrate = -1,
                    count = 1,
                    isVisionMachine = skillMachine.isVisionMachine,
                    sell = skillMachine.sell,
                    resell = skillMachine.resell
                };

                Managers.Data.PlayerInfo.itemList[3].Add(itemTM);
            }
        }

        selectedMonster.itemID = ItemId.None;

        selectedMonster.SaveData(selectedMonsterSerial);

        SceneUpdate();
    }


    // 몬스터의 체력을 회복하는 함수
    public void RestoreHP(int value, int selectedMonsterSerial)
    {
        MonBase selectedMonster = new MonBase();
        selectedMonster.SetMonster(selectedMonsterSerial);

        int remainDamage = selectedMonster.statResult[(int)StatType.HP] - selectedMonster.hpCurrent; // 현재 체력 부족량 계산

        // 회복할 체력량을 결정 (최대 체력 초과 방지)
        int hpToRestore = Mathf.Min(value, remainDamage);

        // 체력을 1씩 회복시키는 코루틴 실행
        StartCoroutine(RestoreHPGradually(hpToRestore, selectedMonsterSerial));
    }

    // 체력을 1씩 회복시키는 코루틴
    IEnumerator RestoreHPGradually(int amount, int selectedMonsterSerial)
    {
        for (int i = 0; i <= amount; i++)
        {
            Managers.Data.poketmonData[selectedMonsterSerial].curHp++; // 체력을 1씩 회복

            SceneUpdate(); // 화면 갱신

            yield return new WaitForSecondsRealtime(0.1f); // 회복 사이에 대기
        }

        isAllDone = true;
        Debug.Log("Done");
    }

    public void UsingTMItem(PossessionItemData item , int selectedMonsterSerial )
    {
        MonBase selectedMonster = new MonBase();
        selectedMonster.SetMonster(selectedMonsterSerial);

        var newSkill = Managers.Data.skillMachineItemData[item.itemId];

        selectedMonster.skillList.Add(new SkillInfo() { skillId = newSkill.skillId, pp = newSkill.maxPP, maxPP = newSkill.maxPP });

        if(!newSkill.isVisionMachine)
        {
            var innerList = Managers.Data.PlayerInfo.itemList[3];

            // 하나 있을 시 아이템 제거 후 바로 BackpackUI 로 이동
            if (item.count <= 1)
            {
                for(int i = 0; i < innerList.Count; i++)
                {
                    if (innerList[i].Equals(item))
                    {
                        innerList.RemoveAt(i);
                    }
                }

                Load("Backpack_UIScene");
            }

            // 아니라면 제거 만 함
            else
            {
                for (int i = 0; i < innerList.Count; i++)
                {
                    if (innerList[i].Equals(item))
                    {
                        innerList.RemoveAt(i);
                    }
                }
            }
        }

        else
            Load("Backpack_UIScene");
    }
}
