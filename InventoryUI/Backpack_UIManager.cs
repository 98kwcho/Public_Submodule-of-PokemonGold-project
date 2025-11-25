using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class Backpack_UIManager : MonoBehaviour
{
    public static bool isOpenBackpackUI;
    public static bool isitemUsed;
    public static bool isInputBlocked = false;

    public Image BackpackImage;
    public Image BackpackText;

    public Image BackpackBackGround;
    public Image BackpackSelect;
    public Image BackpackSelect_tm;
    public Image BackpackSelect_toss;
    public Image BackpackSelect_toss_Count;

    public Sprite BackpackBackGround_origin;
    public Sprite BackpackBackGround_tm;

    public Sprite[] BackpackImageSprites;
    public Sprite[] BackpackTextSprites;
    public Sprite[] ArrowSprites;

    public RectTransform uiImage01;
    public RectTransform uiImage02;
    public RectTransform uiImage03;
    public RectTransform uiImage04;
    public float moveDistance = 16.0f;

    public GameObject[] TextGroups;
    public GameObject[] CountGroups;
    public GameObject MainText;
    public Text[] tm_Num;
    public Text toss_Count;

    public List<Sprite> fontSprites; // 각 문자를 위한 스프라이트 리스트
    public GameObject characterPrefab; // UI Image 프리팹 (문자를 담을 오브젝트)
    public Transform parentTransform; // 캐릭터들이 배치될 부모 오브젝트 

    private TextDisplayManager textDisplayManager; // TextDisplayManager 클래스


    int index = 0;
    int select_index = 0;
    int select_category = 0;
    int select_toss = 0;
    int pointing = 0;
    int toss_count = 1;


    private void OnEnable()
    {
        isOpenBackpackUI = true;
        
    }

    private void OnDisable()
    {
        isOpenBackpackUI = false;
    }

    // Start is called before the first frame update
    void Start()
    {

        BackpackImage.sprite = BackpackImageSprites[index];
        BackpackText.sprite = BackpackTextSprites[index];

        // TextDisplayManager 초기화
        textDisplayManager = new TextDisplayManager(fontSprites, characterPrefab, parentTransform);

        // 텍스트 출력

        SceneUpdate(index);
        var innerList = Managers.Data.PlayerInfo.itemList[index];

        if(innerList.Count > 0)
        {
            MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;

        }

    }

    // Update is called once per frame
    void Update()
    {
        if (isInputBlocked)
        {
            return;
        }

        switch (Managers.Data.PlayerInfo.backPackUIState)
        {
            case BackPackUIState.Unknown:
                break;
            case BackPackUIState.BackPack:
                {
                    if (Managers.Data.PlayerInfo.itemList[index].Count == 0)
                    {
                        uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, -12, 0);
                        select_index = -100;
                        MainText.GetComponent<Text>().text = "";

                        if (Input.GetKeyDown(KeyCode.Z))
                        {
                            var innerList = Managers.Data.PlayerInfo.itemList[index];

                            if (select_index == -100)
                            {
                                MenuManager.isInputBlocked = false;
                                Scene sceneToUnload = SceneManager.GetSceneByName("Backpack_UIScene");
                                SceneManager.UnloadSceneAsync(sceneToUnload);
                            }
                        }

                        // 오른쪽 화살표 키가 눌리면 
                        if (Input.GetKeyDown(KeyCode.RightArrow))
                        {
                            if (index < 3)
                            {
                                index++;
                                pointing = 0;
                                select_index = 0;
                                BackpackImage.sprite = BackpackImageSprites[index];
                                BackpackText.sprite = BackpackTextSprites[index];
                                uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 52, 0);
                                var innerList = Managers.Data.PlayerInfo.itemList[index];

                                if (innerList.Count > 0)
                                {
                                    if (string.IsNullOrEmpty(innerList[select_index].itemDescription))
                                    {
                                        MainText.GetComponent<Text>().text = "";
                                    }
                                    else
                                    {
                                        MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                    }
                                }

                                SceneUpdate(index);
                            }
                        }

                        // 왼쪽 화살표 키가 눌리면 
                        if (Input.GetKeyDown(KeyCode.LeftArrow))
                        {
                            if (index > 0)
                            {
                                index--;

                                pointing = 0;
                                select_index = 0;
                                BackpackImage.sprite = BackpackImageSprites[index];
                                BackpackText.sprite = BackpackTextSprites[index];
                                uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 52, 0);
                                var innerList = Managers.Data.PlayerInfo.itemList[index];
                                if (innerList.Count > 0)
                                {
                                    if (string.IsNullOrEmpty(innerList[select_index].itemDescription))
                                    {
                                        MainText.GetComponent<Text>().text = "";
                                    }
                                    else
                                    {
                                        MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                    }
                                }
                                SceneUpdate(index);
                            }
                        }

                        if (Input.GetKeyDown(KeyCode.X))
                        {
                            MenuManager.isInputBlocked = false;
                            Scene sceneToUnload = SceneManager.GetSceneByName("Backpack_UIScene");
                            SceneManager.UnloadSceneAsync(sceneToUnload);
                        }
                    }

                    else
                    {
                        if (BackpackSelect_toss_Count.gameObject.activeSelf)
                        {
                            // 위쪽 화살표 키가 눌리면 
                            if (Input.GetKeyDown(KeyCode.UpArrow))
                            {
                                if (toss_count == 1)
                                    toss_count = Managers.Data.PlayerInfo.selectedItem.count;
                                else
                                    toss_count--;

                                toss_Count.text = toss_count.ToString("D2");
                            }

                            // 아래쪽 화살표 키가 눌리면 
                            if (Input.GetKeyDown(KeyCode.DownArrow))
                            {
                                if (toss_count == Managers.Data.PlayerInfo.selectedItem.count)
                                    toss_count = 1;
                                else
                                    toss_count++;

                                toss_Count.text = toss_count.ToString("D2");
                            }

                            if (Input.GetKeyDown(KeyCode.Z))
                            {
                                Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                                BackpackSelect_toss_Count.gameObject.SetActive(false);
                                BackpackSelect_toss.gameObject.SetActive(true);
                                uiImage04.localPosition = new Vector3(uiImage04.localPosition.x, 9f, 0);
                                MainText.gameObject.GetComponent<Text>().text = "Do you really want to throw it away?";
                            }

                            if (Input.GetKeyDown(KeyCode.X))
                            {
                                Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                                uiImage02.gameObject.GetComponent<Image>().sprite = ArrowSprites[2];
                                BackpackSelect_toss_Count.gameObject.SetActive(false);
                                MainText.gameObject.GetComponent<Text>().text = Managers.Data.PlayerInfo.selectedItem.itemDescription;
                            }
                        }

                        // 가방 아이템 선택 후 count 선택 완료 시 
                        else if (BackpackSelect_toss.gameObject.activeSelf)
                        {
                            // 위쪽 화살표 키가 눌리면 
                            if (Input.GetKeyDown(KeyCode.UpArrow))
                            {
                                if (uiImage04.localPosition.y < 9)
                                {
                                    uiImage04.localPosition += new Vector3(0, moveDistance, 0);
                                    select_toss--;
                                }
                            }

                            // 아래쪽 화살표 키가 눌리면 
                            if (Input.GetKeyDown(KeyCode.DownArrow))
                            {
                                if (uiImage04.localPosition.y > -7)
                                {
                                    uiImage04.localPosition += new Vector3(0, -moveDistance, 0);
                                    select_toss++;
                                }
                            }

                            if (Input.GetKeyDown(KeyCode.Z))
                            {
                                Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                                if (select_toss == 0)
                                {
                                    for (int i = 0; i < toss_count; i++)
                                    {
                                        if (index == 0)
                                            Managers.Data.PlayerInfo.itemList[0].Remove(Managers.Data.PlayerInfo.selectedItem);

                                        else if (index == 1)
                                            Managers.Data.PlayerInfo.itemList[1].Remove(Managers.Data.PlayerInfo.selectedItem);

                                        else if (index == 2)
                                            Managers.Data.PlayerInfo.itemList[2].Remove(Managers.Data.PlayerInfo.selectedItem);

                                        else if (index == 3)
                                            Managers.Data.PlayerInfo.itemList[3].Remove(Managers.Data.PlayerInfo.selectedItem);
                                    }

                                    SceneUpdate(index);
                                    toss_count = 1;
                                    uiImage02.gameObject.GetComponent<Image>().sprite = ArrowSprites[2];
                                    BackpackSelect_toss.gameObject.SetActive(false);
                                    BackpackSelect.gameObject.SetActive(false);
                                    Managers.Data.PlayerInfo.selectedItem = null;
                                    select_index--;
                                    uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[0];
                                    uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                }

                                else
                                {
                                    toss_count = 1;
                                    uiImage02.gameObject.GetComponent<Image>().sprite = ArrowSprites[2];
                                    BackpackSelect_toss.gameObject.SetActive(false);
                                    MainText.gameObject.GetComponent<Text>().text = Managers.Data.PlayerInfo.selectedItem.itemDescription;
                                }
                            }

                            if (Input.GetKeyDown(KeyCode.X))
                            {
                                Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                                toss_count = 1;
                                uiImage02.gameObject.GetComponent<Image>().sprite = ArrowSprites[2];
                                BackpackSelect_toss.gameObject.SetActive(false);
                                MainText.gameObject.GetComponent<Text>().text = Managers.Data.PlayerInfo.selectedItem.itemDescription;
                            }
                        }

                        // 가방 아이템 선택 후 
                        else if (BackpackSelect.gameObject.activeSelf)
                        {
                            // 위쪽 화살표 키가 눌리면 
                            if (Input.GetKeyDown(KeyCode.UpArrow))
                            {
                                if (uiImage02.localPosition.y < 25)
                                {
                                    uiImage02.localPosition += new Vector3(0, moveDistance, 0);
                                    select_category--;
                                }
                            }

                            // 아래쪽 화살표 키가 눌리면 
                            if (Input.GetKeyDown(KeyCode.DownArrow))
                            {
                                if (uiImage02.localPosition.y > -23)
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
                                    Managers.Data.PlayerInfo.pokemonUIState = PokemonUIState.BackPack_Use;
                                    Load("Pokemon_SelectUIScene");
                                    isInputBlocked = true;
                                }

                                else if (select_category == 1)
                                {
                                    Managers.Data.PlayerInfo.pokemonUIState = PokemonUIState.BackPack_Give;
                                    Load("Pokemon_SelectUIScene");
                                    isInputBlocked = true;
                                }

                                else if (select_category == 2)
                                {
                                    uiImage02.gameObject.GetComponent<Image>().sprite = ArrowSprites[3];
                                    BackpackSelect_toss_Count.gameObject.SetActive(true);
                                    toss_Count.text = toss_count.ToString("D2");
                                    MainText.gameObject.GetComponent<Text>().text = "How many would you like to throw away?";
                                }

                                else if (select_category == 3)
                                {
                                    Managers.Data.PlayerInfo.selectedItem = null;
                                    BackpackSelect.gameObject.SetActive(!BackpackSelect.gameObject.activeSelf);

                                    if (BackpackSelect.gameObject.activeSelf)
                                    {
                                        uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[1];
                                    }

                                    else
                                    {
                                        uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[0];
                                    }
                                }
                            }
                        }

                        // 기술 머신 선택 후
                        else if (BackpackSelect_tm.gameObject.activeSelf)
                        {
                            // 위쪽 화살표 키가 눌리면 
                            if (Input.GetKeyDown(KeyCode.UpArrow))
                            {
                                if (uiImage03.localPosition.y < 16.5)
                                {
                                    uiImage03.localPosition += new Vector3(0, moveDistance, 0);
                                    select_category--;
                                }
                            }

                            // 아래쪽 화살표 키가 눌리면 
                            if (Input.GetKeyDown(KeyCode.DownArrow))
                            {
                                if (uiImage03.localPosition.y > -15.5)
                                {
                                    uiImage03.localPosition += new Vector3(0, -moveDistance, 0);
                                    select_category++;
                                }
                            }

                            if (Input.GetKeyDown(KeyCode.Z))
                            {
                                Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                                if (select_category == 0)
                                {
                                    Managers.Data.PlayerInfo.pokemonUIState = PokemonUIState.BackPack_Use_TM;
                                    Load("Pokemon_SelectUIScene");
                                    isInputBlocked = true;
                                }

                                else if (select_category == 1)
                                {
                                    Managers.Data.PlayerInfo.pokemonUIState = PokemonUIState.BackPack_Give_TM;
                                    Load("Pokemon_SelectUIScene");
                                    isInputBlocked = true;
                                }

                                else if (select_category == 2)
                                {
                                    Managers.Data.PlayerInfo.selectedItem = null;

                                    BackpackSelect_tm.gameObject.SetActive(!BackpackSelect_tm.gameObject.activeSelf);

                                    if (BackpackSelect_tm.gameObject.activeSelf)
                                    {
                                        uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[1];
                                    }

                                    else
                                    {
                                        uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[0];
                                    }
                                }
                            }
                        }

                        else
                        {
                            // 위쪽 화살표 키가 눌리면 
                            if (Input.GetKeyDown(KeyCode.UpArrow))
                            {
                                var innerList = Managers.Data.PlayerInfo.itemList[index];

                                if (index == 3)
                                {

                                    if (uiImage01.localPosition.y < 52 && innerList.Count != 0)
                                    {
                                        uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                        select_index--;
                                        MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                    }

                                    else if (uiImage01.localPosition.y == 52 && pointing > 0)
                                    {
                                        pointing--;
                                        select_index--;

                                        for (int i = 0; i < 5; i++)
                                        {

                                            TextGroups[i].gameObject.GetComponent<Text>().text = innerList[pointing + i].itemName;
                                            CountGroups[i].gameObject.GetComponent<Text>().text = "X " + innerList[pointing + i].count.ToString();
                                            tm_Num[i].text = innerList[pointing + i].skillId.ToString();
                                        }
                                        MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                    }
                                }

                                else
                                {
                                    if (uiImage01.localPosition.y < 52 && innerList.Count != 0)
                                    {

                                        if (innerList.Count < 4 && uiImage01.localPosition.y == -12.0)
                                        {
                                            uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 52 - (16 * (innerList.Count - 1)), 0);
                                            select_index = innerList.Count - 1;
                                            MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                        }

                                        else
                                        {
                                            if (select_index == -100)
                                                select_index = innerList.Count;
                                            uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                            select_index--;
                                            MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                        }
                                    }


                                    else if (uiImage01.localPosition.y == 52 && pointing > 0)
                                    {
                                        pointing--;
                                        select_index--;

                                        for (int i = 0; i < 4; i++)
                                        {
                                            TextGroups[i].gameObject.GetComponent<Text>().text = innerList[pointing + i].itemName;
                                            CountGroups[i].gameObject.GetComponent<Text>().text = "X " + innerList[pointing + i].count.ToString();
                                            tm_Num[i].text = innerList[pointing + i].skillId.ToString();
                                        }
                                        MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                    }
                                }
                            }

                            // 아래쪽 화살표 키가 눌리면 
                            if (Input.GetKeyDown(KeyCode.DownArrow))
                            {
                                var innerList = Managers.Data.PlayerInfo.itemList[index];
                                if (index == 3)
                                {
                                    if (uiImage01.localPosition.y >= -12.0 && innerList.Count != 0)
                                    {
                                        if (innerList.Count < 4)
                                        {
                                            if (uiImage01.localPosition.y != 52 - (16 * (innerList.Count - 1)))
                                            {
                                                uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                                select_index++;
                                                MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                            }
                                        }

                                        else
                                        {
                                            if (uiImage01.localPosition.y == -12.0 && pointing + 4 < innerList.Count - 1)
                                            {
                                                pointing++;
                                                select_index++;
                                                for (int i = 0; i < 5; i++)
                                                {
                                                    TextGroups[i].gameObject.GetComponent<Text>().text = innerList[pointing + i].itemName;
                                                    CountGroups[i].gameObject.GetComponent<Text>().text = "X " + innerList[pointing + i].count.ToString();
                                                    tm_Num[i].text = innerList[pointing + i].skillId.ToString();
                                                }
                                                MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;

                                            }

                                            else if (uiImage01.localPosition.y > -12.0)
                                            {
                                                uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                                select_index++;
                                                MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                            }
                                        }
                                    }
                                }

                                else
                                {
                                    if (uiImage01.localPosition.y > -12.0)
                                    {
                                        if (innerList.Count < 4)
                                        {
                                            if (innerList.Count == 0)
                                            {
                                                uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, -12, 0);
                                                select_index = -100;
                                                MainText.GetComponent<Text>().text = "";
                                            }

                                            else if (uiImage01.localPosition.y == 52 - (16 * (innerList.Count - 1)))
                                            {
                                                uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, -12, 0);
                                                select_index = -100;
                                                MainText.GetComponent<Text>().text = "";
                                            }

                                            else
                                            {
                                                uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                                select_index++;
                                                MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                            }
                                        }

                                        else
                                        {
                                            if (uiImage01.localPosition.y == 4.0 && pointing + 3 < innerList.Count - 1)
                                            {
                                                pointing++;
                                                select_index++;

                                                for (int i = 0; i < 4; i++)
                                                {
                                                    TextGroups[i].gameObject.GetComponent<Text>().text = innerList[pointing + i].itemName;
                                                    CountGroups[i].gameObject.GetComponent<Text>().text = "X " + innerList[pointing + i].count.ToString();
                                                }
                                                MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                            }

                                            else
                                            {
                                                uiImage01.localPosition += new Vector3(0, -moveDistance, 0);

                                                if (uiImage01.localPosition.y == -12)
                                                {

                                                    select_index = -100;
                                                    MainText.GetComponent<Text>().text = "";
                                                }


                                                else
                                                {
                                                    select_index++;
                                                    MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                                }

                                            }
                                        }
                                    }
                                }
                            }

                            // 오른쪽 화살표 키가 눌리면 
                            if (Input.GetKeyDown(KeyCode.RightArrow))
                            {
                                if (index < 3)
                                {
                                    index++;
                                    pointing = 0;
                                    select_index = 0;
                                    BackpackImage.sprite = BackpackImageSprites[index];
                                    BackpackText.sprite = BackpackTextSprites[index];
                                    uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 52, 0);
                                    var innerList = Managers.Data.PlayerInfo.itemList[index];

                                    if (innerList.Count > 0)
                                    {
                                        if (string.IsNullOrEmpty(innerList[select_index].itemDescription))
                                        {
                                            MainText.GetComponent<Text>().text = "";
                                        }
                                        else
                                        {
                                            MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                        }
                                    }

                                    SceneUpdate(index);
                                }
                            }

                            // 왼쪽 화살표 키가 눌리면 
                            if (Input.GetKeyDown(KeyCode.LeftArrow))
                            {
                                if (index > 0)
                                {
                                    index--;

                                    pointing = 0;
                                    select_index = 0;
                                    BackpackImage.sprite = BackpackImageSprites[index];
                                    BackpackText.sprite = BackpackTextSprites[index];
                                    uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 52, 0);
                                    var innerList = Managers.Data.PlayerInfo.itemList[index];
                                    if (innerList.Count > 0)
                                    {
                                        if (string.IsNullOrEmpty(innerList[select_index].itemDescription))
                                        {
                                            MainText.GetComponent<Text>().text = "";
                                        }
                                        else
                                        {
                                            MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                        }
                                    }
                                    SceneUpdate(index);
                                }
                            }

                            if (Input.GetKeyDown(KeyCode.Z))
                            {
                                if (index == 3)
                                {
                                    var innerList = Managers.Data.PlayerInfo.itemList[index];
                                    Managers.Data.PlayerInfo.selectedItem = innerList[select_index];
                                    BackpackSelect_tm.gameObject.SetActive(!BackpackSelect_tm.gameObject.activeSelf);
                                    uiImage03.localPosition = new Vector3(uiImage03.localPosition.x, 16.5f, 0);
                                    select_category = 0;

                                    if (BackpackSelect_tm.gameObject.activeSelf)
                                    {
                                        uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[1];
                                    }

                                    else
                                    {
                                        uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[0];
                                    }
                                }

                                else
                                {
                                    if (select_index == -100)
                                    {
                                        MenuManager.isInputBlocked = false;
                                        Scene sceneToUnload = SceneManager.GetSceneByName("Backpack_UIScene");
                                        SceneManager.UnloadSceneAsync(sceneToUnload);
                                    }
                                    else
                                    {
                                        var innerList = Managers.Data.PlayerInfo.itemList[index];
                                        Managers.Data.PlayerInfo.selectedItem = innerList[select_index];
                                        BackpackSelect.gameObject.SetActive(!BackpackSelect.gameObject.activeSelf);
                                        uiImage02.localPosition = new Vector3(uiImage02.localPosition.x, 25, 0);
                                        select_category = 0;

                                        if (BackpackSelect.gameObject.activeSelf)
                                        {
                                            uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[1];
                                        }

                                        else
                                        {
                                            uiImage01.gameObject.GetComponent<Image>().sprite = ArrowSprites[0];
                                        }
                                    }

                                }
                                Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                            }

                            if (Input.GetKeyDown(KeyCode.X))
                            {
                                Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                                MenuManager.isInputBlocked = false;
                                Scene sceneToUnload = SceneManager.GetSceneByName("Backpack_UIScene");
                                SceneManager.UnloadSceneAsync(sceneToUnload);
                            }
                        }
                    }
                }
                break;
            case BackPackUIState.PokemonGive:
                {
                    // 위쪽 화살표 키가 눌리면 
                    if (Input.GetKeyDown(KeyCode.UpArrow))
                    {
                        var innerList = Managers.Data.PlayerInfo.itemList[index];

                        if (index == 3)
                        {

                            if (uiImage01.localPosition.y < 52 && innerList.Count != 0)
                            {
                                uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                select_index--;
                                MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                            }

                            else if (uiImage01.localPosition.y == 52 && pointing > 0)
                            {
                                pointing--;
                                select_index--;

                                for (int i = 0; i < 5; i++)
                                {

                                    TextGroups[i].gameObject.GetComponent<Text>().text = innerList[pointing + i].itemName;
                                    CountGroups[i].gameObject.GetComponent<Text>().text = "X " + innerList[pointing + i].count.ToString();
                                    tm_Num[i].text = innerList[pointing + i].skillId.ToString();
                                }
                                MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                            }
                        }

                        else
                        {
                            if (uiImage01.localPosition.y < 52 && innerList.Count != 0)
                            {

                                if (innerList.Count < 4 && uiImage01.localPosition.y == -12.0)
                                {
                                    uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 52 - (16 * (innerList.Count - 1)), 0);
                                    select_index = innerList.Count - 1;
                                    MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                }

                                else
                                {
                                    if (select_index == -100)
                                        select_index = innerList.Count;
                                    uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                    select_index--;
                                    MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                }
                            }


                            else if (uiImage01.localPosition.y == 52 && pointing > 0)
                            {
                                pointing--;
                                select_index--;

                                for (int i = 0; i < 4; i++)
                                {
                                    TextGroups[i].gameObject.GetComponent<Text>().text = innerList[pointing + i].itemName;
                                    CountGroups[i].gameObject.GetComponent<Text>().text = "X " + innerList[pointing + i].count.ToString();
                                    tm_Num[i].text = innerList[pointing + i].skillId.ToString();
                                }
                                MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                            }
                        }
                    }

                    // 아래쪽 화살표 키가 눌리면 
                    if (Input.GetKeyDown(KeyCode.DownArrow))
                    {
                        var innerList = Managers.Data.PlayerInfo.itemList[index];
                        if (index == 3)
                        {
                            if (uiImage01.localPosition.y >= -12.0 && innerList.Count != 0)
                            {
                                if (innerList.Count < 4)
                                {
                                    if (uiImage01.localPosition.y != 52 - (16 * (innerList.Count - 1)))
                                    {
                                        uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                        select_index++;
                                        MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                    }
                                }

                                else
                                {
                                    if (uiImage01.localPosition.y == -12.0 && pointing + 4 < innerList.Count - 1)
                                    {
                                        pointing++;
                                        select_index++;
                                        for (int i = 0; i < 5; i++)
                                        {
                                            TextGroups[i].gameObject.GetComponent<Text>().text = innerList[pointing + i].itemName;
                                            CountGroups[i].gameObject.GetComponent<Text>().text = "X " + innerList[pointing + i].count.ToString();
                                            tm_Num[i].text = innerList[pointing + i].skillId.ToString();
                                        }
                                        MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;

                                    }

                                    else if (uiImage01.localPosition.y > -12.0)
                                    {
                                        uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                        select_index++;
                                        MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                    }
                                }
                            }
                        }

                        else
                        {
                            if (uiImage01.localPosition.y > -12.0)
                            {
                                if (innerList.Count < 4)
                                {
                                    if (innerList.Count == 0)
                                    {
                                        uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, -12, 0);
                                        select_index = -100;
                                        MainText.GetComponent<Text>().text = "";
                                    }

                                    else if (uiImage01.localPosition.y == 52 - (16 * (innerList.Count - 1)))
                                    {
                                        uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, -12, 0);
                                        select_index = -100;
                                        MainText.GetComponent<Text>().text = "";
                                    }

                                    else
                                    {
                                        uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                        select_index++;
                                        MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                    }
                                }

                                else
                                {
                                    if (uiImage01.localPosition.y == 4.0 && pointing + 3 < innerList.Count - 1)
                                    {
                                        pointing++;
                                        select_index++;

                                        for (int i = 0; i < 4; i++)
                                        {
                                            TextGroups[i].gameObject.GetComponent<Text>().text = innerList[pointing + i].itemName;
                                            CountGroups[i].gameObject.GetComponent<Text>().text = "X " + innerList[pointing + i].count.ToString();
                                        }
                                        MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                    }

                                    else
                                    {
                                        uiImage01.localPosition += new Vector3(0, -moveDistance, 0);

                                        if (uiImage01.localPosition.y == -12)
                                        {

                                            select_index = -100;
                                            MainText.GetComponent<Text>().text = "";
                                        }


                                        else
                                        {
                                            select_index++;
                                            MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                        }

                                    }
                                }
                            }
                        }

                    }
                    // 오른쪽 화살표 키가 눌리면 
                    if (Input.GetKeyDown(KeyCode.RightArrow))
                    {
                        if (index < 3)
                        {
                            index++;
                            pointing = 0;
                            select_index = 0;
                            BackpackImage.sprite = BackpackImageSprites[index];
                            BackpackText.sprite = BackpackTextSprites[index];
                            uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 52, 0);
                            var innerList = Managers.Data.PlayerInfo.itemList[index];

                            if (string.IsNullOrEmpty(innerList[select_index].itemDescription))
                            {
                                MainText.GetComponent<Text>().text = "";
                            }
                            else
                            {
                                MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                            }

                            SceneUpdate(index);
                        }
                    }

                    // 왼쪽 화살표 키가 눌리면 
                    if (Input.GetKeyDown(KeyCode.LeftArrow))
                    {
                        if (index > 0)
                        {
                            index--;

                            pointing = 0;
                            select_index = 0;
                            BackpackImage.sprite = BackpackImageSprites[index];
                            BackpackText.sprite = BackpackTextSprites[index];
                            uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 52, 0);
                            var innerList = Managers.Data.PlayerInfo.itemList[index];

                            if (string.IsNullOrEmpty(innerList[select_index].itemDescription))
                            {
                                MainText.GetComponent<Text>().text = "";
                            }
                            else
                            {
                                MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                            }

                            SceneUpdate(index);
                        }
                    }

                    if (Input.GetKeyDown(KeyCode.Z))
                    {
                        Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                        var innerList = Managers.Data.PlayerInfo.itemList[index];

                        if (index == 3)
                        {
                            Managers.Data.PlayerInfo.selectedItem = innerList[select_index];

                            GiveItem(Managers.Data.PlayerInfo.selectedItem, Managers.Data.PlayerInfo.selectedMonSerialNum);
                        }

                        else
                        {
                            if (select_index == -100)
                            {
                                Scene sceneToUnload = SceneManager.GetSceneByName("Backpack_UIScene");
                                SceneManager.UnloadSceneAsync(sceneToUnload);
                                Pokemon_SelectUIManager.isInputBlocked = false;
                            }
                            else
                            {
                                Managers.Data.PlayerInfo.selectedItem = innerList[select_index];

                                GiveItem(Managers.Data.PlayerInfo.selectedItem, Managers.Data.PlayerInfo.selectedMonSerialNum);

                                Scene sceneToUnload = SceneManager.GetSceneByName("Backpack_UIScene");
                                SceneManager.UnloadSceneAsync(sceneToUnload);
                                Pokemon_SelectUIManager.isInputBlocked = false;
                            }

                        }
                    }
                }
                break;
            case BackPackUIState.InBattle:
                {
                   if (Managers.Data.PlayerInfo.itemList[index].Count == 0)
                    {
                        uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, -12, 0);
                        select_index = -100;
                        MainText.GetComponent<Text>().text = "";

                        if (Input.GetKeyDown(KeyCode.Z))
                        {
                            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                            var innerList = Managers.Data.PlayerInfo.itemList[index];

                            if (select_index == -100)
                            {
                                MenuManager.isInputBlocked = false;
                                Scene sceneToUnload = SceneManager.GetSceneByName("Backpack_UIScene");
                                SceneManager.UnloadSceneAsync(sceneToUnload);
                            }
                        }

                        // 오른쪽 화살표 키가 눌리면 
                        if (Input.GetKeyDown(KeyCode.RightArrow))
                        {
                            if (index < 3)
                            {
                                index++;
                                pointing = 0;
                                select_index = 0;
                                BackpackImage.sprite = BackpackImageSprites[index];
                                BackpackText.sprite = BackpackTextSprites[index];
                                uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 52, 0);
                                var innerList = Managers.Data.PlayerInfo.itemList[index];

                                if (innerList.Count > 0)
                                {
                                    if (string.IsNullOrEmpty(innerList[select_index].itemDescription))
                                    {
                                        MainText.GetComponent<Text>().text = "";
                                    }
                                    else
                                    {
                                        MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                    }
                                }

                                SceneUpdate(index);
                            }
                        }

                        // 왼쪽 화살표 키가 눌리면 
                        if (Input.GetKeyDown(KeyCode.LeftArrow))
                        {
                            if (index > 0)
                            {
                                index--;

                                pointing = 0;
                                select_index = 0;
                                BackpackImage.sprite = BackpackImageSprites[index];
                                BackpackText.sprite = BackpackTextSprites[index];
                                uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 52, 0);
                                var innerList = Managers.Data.PlayerInfo.itemList[index];
                                if (innerList.Count > 0)
                                {
                                    if (string.IsNullOrEmpty(innerList[select_index].itemDescription))
                                    {
                                        MainText.GetComponent<Text>().text = "";
                                    }
                                    else
                                    {
                                        MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                    }
                                }
                                SceneUpdate(index);
                            }
                        }

                        if (Input.GetKeyDown(KeyCode.X))
                        {
                            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                            Scene sceneToUnload = SceneManager.GetSceneByName("Backpack_UIScene");
                            SceneManager.UnloadSceneAsync(sceneToUnload);
                        }
                    }

                   else
                    {                    
                        // 위쪽 화살표 키가 눌리면 
                        if (Input.GetKeyDown(KeyCode.UpArrow))
                        {
                            var innerList = Managers.Data.PlayerInfo.itemList[index];

                            if (index == 3)
                            {

                                if (uiImage01.localPosition.y < 52 && innerList.Count != 0)
                                {
                                    uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                    select_index--;
                                    MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                }

                                else if (uiImage01.localPosition.y == 52 && pointing > 0)
                                {
                                    pointing--;
                                    select_index--;

                                    for (int i = 0; i < 5; i++)
                                    {

                                        TextGroups[i].gameObject.GetComponent<Text>().text = innerList[pointing + i].itemName;
                                        CountGroups[i].gameObject.GetComponent<Text>().text = "X " + innerList[pointing + i].count.ToString();
                                        tm_Num[i].text = innerList[pointing + i].skillId.ToString();
                                    }
                                    MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                }
                            }

                            else
                            {
                                if (uiImage01.localPosition.y < 52 && innerList.Count != 0)
                                {

                                    if (innerList.Count < 4 && uiImage01.localPosition.y == -12.0)
                                    {
                                        uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 52 - (16 * (innerList.Count - 1)), 0);
                                        select_index = innerList.Count - 1;
                                        MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                    }

                                    else
                                    {
                                        if (select_index == -100)
                                            select_index = innerList.Count;
                                        uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                                        select_index--;
                                        MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                    }
                                }


                                else if (uiImage01.localPosition.y == 52 && pointing > 0)
                                {
                                    pointing--;
                                    select_index--;

                                    for (int i = 0; i < 4; i++)
                                    {
                                        TextGroups[i].gameObject.GetComponent<Text>().text = innerList[pointing + i].itemName;
                                        CountGroups[i].gameObject.GetComponent<Text>().text = "X " + innerList[pointing + i].count.ToString();
                                        tm_Num[i].text = innerList[pointing + i].skillId.ToString();
                                    }
                                    MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                }
                            }
                        }

                        // 아래쪽 화살표 키가 눌리면 
                        if (Input.GetKeyDown(KeyCode.DownArrow))
                        {
                            var innerList = Managers.Data.PlayerInfo.itemList[index];
                            if (index == 3)
                            {
                                if (uiImage01.localPosition.y >= -12.0 && innerList.Count != 0)
                                {
                                    if (innerList.Count < 4)
                                    {
                                        if (uiImage01.localPosition.y != 52 - (16 * (innerList.Count - 1)))
                                        {
                                            uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                            select_index++;
                                            MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                        }
                                    }

                                    else
                                    {
                                        if (uiImage01.localPosition.y == -12.0 && pointing + 4 < innerList.Count - 1)
                                        {
                                            pointing++;
                                            select_index++;
                                            for (int i = 0; i < 5; i++)
                                            {
                                                TextGroups[i].gameObject.GetComponent<Text>().text = innerList[pointing + i].itemName;
                                                CountGroups[i].gameObject.GetComponent<Text>().text = "X " + innerList[pointing + i].count.ToString();
                                                tm_Num[i].text = innerList[pointing + i].skillId.ToString();
                                            }
                                            MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;

                                        }

                                        else if (uiImage01.localPosition.y > -12.0)
                                        {
                                            uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                            select_index++;
                                            MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                        }
                                    }
                                }
                            }

                            else
                            {
                                if (uiImage01.localPosition.y > -12.0)
                                {
                                    if (innerList.Count < 4)
                                    {
                                        if (innerList.Count == 0)
                                        {
                                            uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, -12, 0);
                                            select_index = -100;
                                            MainText.GetComponent<Text>().text = "";
                                        }

                                        else if (uiImage01.localPosition.y == 52 - (16 * (innerList.Count - 1)))
                                        {
                                            uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, -12, 0);
                                            select_index = -100;
                                            MainText.GetComponent<Text>().text = "";
                                        }

                                        else
                                        {
                                            uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                                            select_index++;
                                            MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                        }
                                    }

                                    else
                                    {
                                        if (uiImage01.localPosition.y == 4.0 && pointing + 3 < innerList.Count - 1)
                                        {
                                            pointing++;
                                            select_index++;

                                            for (int i = 0; i < 4; i++)
                                            {
                                                TextGroups[i].gameObject.GetComponent<Text>().text = innerList[pointing + i].itemName;
                                                CountGroups[i].gameObject.GetComponent<Text>().text = "X " + innerList[pointing + i].count.ToString();
                                            }
                                            MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                        }

                                        else
                                        {
                                            uiImage01.localPosition += new Vector3(0, -moveDistance, 0);

                                            if (uiImage01.localPosition.y == -12)
                                            {

                                                select_index = -100;
                                                MainText.GetComponent<Text>().text = "";
                                            }


                                            else
                                            {
                                                select_index++;
                                                MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                            }

                                        }
                                    }
                                }
                            }
                        }

                        // 오른쪽 화살표 키가 눌리면 
                        if (Input.GetKeyDown(KeyCode.RightArrow))
                        {
                            if (index < 3)
                            {
                                index++;
                                pointing = 0;
                                select_index = 0;
                                BackpackImage.sprite = BackpackImageSprites[index];
                                BackpackText.sprite = BackpackTextSprites[index];
                                uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 52, 0);
                                var innerList = Managers.Data.PlayerInfo.itemList[index];

                                if (innerList.Count > 0)
                                {
                                    if (string.IsNullOrEmpty(innerList[select_index].itemDescription))
                                    {
                                        MainText.GetComponent<Text>().text = "";
                                    }
                                    else
                                    {
                                        MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                    }
                                }
                                SceneUpdate(index);
                            }
                        }

                        // 왼쪽 화살표 키가 눌리면 
                        if (Input.GetKeyDown(KeyCode.LeftArrow))
                        {
                            if (index > 0)
                            {
                                index--;

                                pointing = 0;
                                select_index = 0;
                                BackpackImage.sprite = BackpackImageSprites[index];
                                BackpackText.sprite = BackpackTextSprites[index];
                                uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 52, 0);
                                var innerList = Managers.Data.PlayerInfo.itemList[index];

                                if (innerList.Count > 0)
                                {
                                    if (string.IsNullOrEmpty(innerList[select_index].itemDescription))
                                    {
                                        MainText.GetComponent<Text>().text = "";
                                    }
                                    else
                                    {
                                        MainText.GetComponent<Text>().text = innerList[select_index].itemDescription;
                                    }
                                }

                                SceneUpdate(index);
                            }
                        }


                        if (Input.GetKeyDown(KeyCode.Z))
                        {
                            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                            var innerList = Managers.Data.PlayerInfo.itemList[index];

                            if (select_index == -100)
                            {
                                Scene sceneToUnload = SceneManager.GetSceneByName("Backpack_UIScene");
                                SceneManager.UnloadSceneAsync(sceneToUnload);
                            }
                            else
                            {
                                Managers.Data.PlayerInfo.selectedItem = innerList[select_index];

                                // 도구 일 경우
                                if (index == 1)
                                {
                                    if (BattleManager.isWild)
                                    {
                                        Pokemon_SelectUIManager.UsedItemId = Managers.Data.PlayerInfo.selectedItem.itemId;

                                        Scene sceneToUnload = SceneManager.GetSceneByName("Backpack_UIScene");
                                        SceneManager.UnloadSceneAsync(sceneToUnload);
                                    }

                                    else
                                    {
                                        MainText.GetComponent<Text>().text = "You can't use this";
                                    }
                                }

                                else if (index == 0)
                                {
                                    Debug.Log(Managers.Data.PlayerInfo.selectedItem.itemName);
                                    Managers.Data.PlayerInfo.pokemonUIState = PokemonUIState.InBattle_ItemUse;

                                    Load("Pokemon_SelectUIScene");

                                    isInputBlocked = true;
                                }

                                else
                                {
                                    MainText.GetComponent<Text>().text = "You can't use this";
                                }
                            }
                        }

                        if (Input.GetKeyDown(KeyCode.X))
                        {
                            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                            Scene sceneToUnload = SceneManager.GetSceneByName("Backpack_UIScene");
                            SceneManager.UnloadSceneAsync(sceneToUnload);
                        }
                    }

                }
                break;
            case BackPackUIState.ETC:
                break;
            default:
                break;
        }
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

    private void SceneUpdate(int index)
    {
        if (Managers.Data.PlayerInfo.itemList[index].Count > 0)
        {
            var innerList = Managers.Data.PlayerInfo.itemList[index];

            for (int i = 0; i < 5; i++)
            {
                TextGroups[i].gameObject.GetComponent<Text>().text = "";
                CountGroups[i].gameObject.GetComponent<Text>().text = "";
                tm_Num[i].text = "";
            }
            MainText.GetComponent<Text>().text = "";

            if (index == 3)
            {
                BackpackBackGround.sprite = BackpackBackGround_tm;

                // 우선 한번 개수를 표시하는 오브젝트들을 비활성화
                for (int i = 0; i < 5; i++)
                {
                    TextGroups[i].gameObject.GetComponent<Text>().text = "";
                    CountGroups[i].gameObject.GetComponent<Text>().text = "";
                    tm_Num[i].text = "";
                }

                if (innerList.Count < 5)
                {
                    for (int i = 0; i < innerList.Count; i++)
                    {
                        CountGroups[i].gameObject.SetActive(true);
                        tm_Num[i].gameObject.SetActive(true);
                        TextGroups[i].gameObject.GetComponent<Text>().text = innerList[pointing + i].itemName;
                        CountGroups[i].gameObject.GetComponent<Text>().text = "X " + innerList[pointing + i].count.ToString();
                        tm_Num[i].text = ((int)innerList[pointing + i].skillId).ToString();

                    }
                }
                else
                {
                    for (int i = 0; i < 5; i++)
                    {
                        CountGroups[i].gameObject.SetActive(true);
                        tm_Num[i].gameObject.SetActive(true);
                        TextGroups[i].gameObject.GetComponent<Text>().text = innerList[pointing + i].itemName;
                        CountGroups[i].gameObject.GetComponent<Text>().text = "X " + innerList[pointing + i].count.ToString();
                        tm_Num[i].text = ((int)innerList[pointing + i].skillId).ToString();
                    }
                }
            }

            else
            {
                BackpackBackGround.sprite = BackpackBackGround_origin;

                if (innerList.Count < 4)
                {
                    for (int i = 0; i < innerList.Count; i++)
                    {
                        CountGroups[i].gameObject.SetActive(true);

                        TextGroups[i].gameObject.GetComponent<Text>().text = innerList[pointing + i].itemName;
                        CountGroups[i].gameObject.GetComponent<Text>().text = "X " + innerList[pointing + i].count.ToString();
                    }
                }
                else
                {
                    for (int i = 0; i < 4; i++)
                    {
                        CountGroups[i].gameObject.SetActive(true);

                        TextGroups[i].gameObject.GetComponent<Text>().text = innerList[pointing + i].itemName;
                        CountGroups[i].gameObject.GetComponent<Text>().text = "X " + innerList[pointing + i].count.ToString();
                    }
                }
            }
        }

        else
        {
            for (int i = 0; i < 5; i++)
            {
                TextGroups[i].gameObject.GetComponent<Text>().text = "";
                CountGroups[i].gameObject.GetComponent<Text>().text = "";
                tm_Num[i].text = "";
            }
            MainText.GetComponent<Text>().text = "";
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
                            if (removeItem.Equals(item))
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
                Load("Pokemon_SelectUIScene");
            }
            else
            {
                Debug.Log("Item could not be removed from inventory.");
            }
        }
    }
}
