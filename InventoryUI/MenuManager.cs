using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public static bool isInputBlocked = false;

    public RectTransform uiImage; // UI 이미지의 RectTransform
    public float moveDistance = 16.0f; // 이동 거리
    public GameObject canvas;

    int index = 0;
    private void Start()
    {
        if (Managers.Data.PlayerInfo.itemList == null || Managers.Data.PlayerInfo.itemList.Count < 4)
        {
            Managers.Data.PlayerInfo.itemList = new List<List<PossessionItemData>>();
            for (int i = 0; i < 4; i++)
            {
                Managers.Data.PlayerInfo.itemList.Add(new List<PossessionItemData>());
            }
        }

        //// 테스트를 위한 인벤토리 아이템 등록
        //List<PossessionItemData> innerList = new List<PossessionItemData>();

        //PortionItemData test1 = Managers.Data.portionItemData[ItemId.woundMedicine];
        //innerList.Add(new PossessionItemData()
        //{
        //    itemName = test1.itemName,
        //    itemDescription = test1.command,
        //    itemId = test1.itemId,
        //    value = test1.value,
        //    skillId = SkillId.None,
        //    catchrate = -1,
        //    count = 2,
        //    isVisionMachine = false,
        //    sell = test1.sell,
        //    resell = test1.resell
        //});

        //PortionItemData test2 = Managers.Data.portionItemData[ItemId.goodWoundMedicine];
        //innerList.Add(new PossessionItemData()
        //{
        //    itemName = test2.itemName,
        //    itemDescription = test2.command,
        //    itemId = test2.itemId,
        //    value = test2.value,
        //    skillId = SkillId.None,
        //    catchrate = -1,
        //    count = 1,
        //    isVisionMachine = false,
        //    sell = test2.sell,
        //    resell = test2.resell
        //});

        //PortionItemData test3 = Managers.Data.portionItemData[ItemId.advancedWoundMedicine];
        //innerList.Add(new PossessionItemData()
        //{
        //    itemName = test3.itemName,
        //    itemDescription = test3.command,
        //    itemId = test3.itemId,
        //    value = test3.value,
        //    skillId = SkillId.None,
        //    catchrate = -1,
        //    count = 1,
        //    isVisionMachine = false,
        //    sell = test3.sell,
        //    resell = test3.resell
        //});

        //Managers.Data.PlayerInfo.itemList[0] = innerList;

        //Inventory_Pokemon.Instance.TestAddPokemon2();    /*(PokemonId.Chikorita);*/

        //Managers.Data.PlayerInfo.pokemonListTest[0] = 155;
    }

    void Update()
    {
        if (isInputBlocked)
        {
            return;
        }

        // 위쪽 화살표 키가 눌리면 위로 96 이동
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (uiImage.localPosition.y < 52.0)
            {
                index--;
                uiImage.localPosition += new Vector3(0, moveDistance, 0);
            }
               
        }

        // 아래쪽 화살표 키가 눌리면 아래로 96 이동
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if(uiImage.localPosition.y > -60.0)
            {
                index++;
                uiImage.localPosition += new Vector3(0, -moveDistance, 0);
            }
            
        }

        if(Input.GetKeyDown(KeyCode.Z))
        {
            if (canvas.activeSelf)
            {
                switch (index)
                {
                    // 포켓덱스 씬으로 이동
                    case 0:
                        {

                        }
                        break;

                    // 포켓몬 씬으로 이동
                    case 1:
                        {
                            Managers.Data.PlayerInfo.pokemonUIState = PokemonUIState.Pokemon;
                            Load("Pokemon_SelectUIScene");
                            isInputBlocked = true;
                        }
                        break;

                    // 가방 인벤토리로 이동
                    case 2:
                        {
                            Managers.Data.PlayerInfo.backPackUIState = BackPackUIState.BackPack;
                            Load("Backpack_UIScene");
                            isInputBlocked = true;
                        }
                        break;

                    // 포켓기어로 이동
                    case 3:
                        {

                        }
                        break;

                    // 플레이어의 이름이 들어가야함
                    case 4:
                        {

                        }
                        break;

                    // 데이터 세이브
                    case 5:
                        {
                            Managers.Data.SavePlayerInfo();
                        }
                        break;

                    // 옵션 
                    case 6:
                        {
                            Load("OptionMenu_UIScene");
                            isInputBlocked = true;
                        }
                        break;

                    // 닫기
                    case 7:
                        {
                            canvas.SetActive(false);
                            Player.Instance.SetInteractionState(true);
                            Destroy(this.gameObject);
                        }
                        break;
                }
            }
            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
        }

        if(Input.GetKeyDown(KeyCode.X))
        {
            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
            canvas.SetActive(false);
            Player.Instance.SetInteractionState(true);
            Destroy(this.gameObject);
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

}
