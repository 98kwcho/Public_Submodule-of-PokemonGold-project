using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class ShopBuy_UIManager : MonoBehaviour
{
    [SerializeField] public ShopInventory_CherrygroveCity shop;
    //[SerializeField] public ShopInventory_VioletCity shop1;
    //[SerializeField] public ShopInventory_AzaleaTown shop2;
    public RectTransform uiImage01;
    public RectTransform uiImage02;

    public Image playerGold;
    public Image buy_Count;
    public Image final_choice;
    public Image upArrow;
    public Image downArrow;

    public Text playerGold_text;
    public Text buy_Count_text;
    public Text MainText;

    public Text[] ItemName;
    public Text[] ItemPrice;

    public float moveDistance = 16f;

    int select_index = 0;
    int select_category = 0;
    int count = 1;
    int totalprice = 0;
    // Start is called before the first frame update
    void Start()
    {
        shop.Init();
        SceneUpdate();

        MainText.text = shop.ShopItems[select_index].GetItemDescription();
    }

    // Update is called once per frame
    void Update()
    {
        if(buy_Count.gameObject.activeSelf)
        {

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                shop.selectedItem = null;

                buy_Count.gameObject.SetActive(false);
            }

            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                if(count == 1)
                {
                    count = 99;
                }
                else
                {
                    count--;
                }

                buy_Count_text.text = count.ToString("D2");
            }

            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                if (count == 99)
                {
                    count = 1;
                }
                else
                {
                    count++;
                }

                buy_Count_text.text = count.ToString("D2");
            }

            if (Input.GetKeyDown(KeyCode.Z))
            {
                Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                buy_Count.gameObject.SetActive(false);
                uiImage02.localPosition = new Vector3(uiImage02.localPosition.x, 9, 0);
                final_choice.gameObject.SetActive(true);

            }

            if (Input.GetKeyDown(KeyCode.X))
            {
                shop.selectedItem = null;

                buy_Count.gameObject.SetActive(false);
            }
        }

        else if(final_choice.gameObject.activeSelf)
        {

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                shop.selectedItem = null;

                final_choice.gameObject.SetActive(false);
            }

            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                if (uiImage02.localPosition.y < 9)
                {
                    uiImage02.localPosition += new Vector3(0, moveDistance, 0);
                    select_category--;
                }
            }

            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                if (uiImage02.localPosition.y > -7)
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
                    totalprice = count * (int)shop.selectedItem.GetSell();

                    if (Managers.Data.PlayerInfo.gold >= totalprice)
                    {

                        if (Managers.Data.PlayerInfo.itemList == null || Managers.Data.PlayerInfo.itemList.Count < 4)
                        {
                            Managers.Data.PlayerInfo.itemList = new List<List<PossessionItemData>>();
                            for (int i = 0; i < 4; i++)
                            {
                                Managers.Data.PlayerInfo.itemList.Add(new List<PossessionItemData>());
                            }
                        }

                        for (int j = 0; j < count; j++)
                        {
                            bool isExist = false;
                            var itemId = shop.selectedItem.GetItemId();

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

                                if (isExist == false)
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
                        }

                        Managers.Data.PlayerInfo.gold = Managers.Data.PlayerInfo.gold - totalprice;

                        shop.selectedItem = null;

                        final_choice.gameObject.SetActive(false);
                    }

                    else
                    {
                        MainText.text = "Not Enough Money";
                    }
                }

                else
                {
                    shop.selectedItem = null;
                    totalprice = 0;
                    final_choice.gameObject.SetActive(false);
                }
            }

            if (Input.GetKeyDown(KeyCode.X))
            {
                shop.selectedItem = null;

                final_choice.gameObject.SetActive(false);
            }
        }

        else
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ShopMainUIManager.isInputBlocked = false;
                Scene sceneToUnload = SceneManager.GetSceneByName(("ShopBuy_UIScene"));
                SceneManager.UnloadSceneAsync(sceneToUnload);
            }

            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                if(uiImage01.localPosition.y < 36)
                {
                    uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                    select_index--;
                }

                else if (uiImage01.localPosition.y == 36 && select_index > 0)
                {
                    select_index--;

                    for (int i = 0; i < 4; i++)
                    {
                        ItemName[i].text = shop.ShopItems[select_index + i].GetItemName();
                        ItemPrice[i].text = shop.ShopItems[select_index + i].GetSell().ToString();
                    }
                }

                MainText.text = shop.ShopItems[select_index].GetItemDescription();
            }

            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                if (uiImage01.localPosition.y > -12)
                {
                    uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                    select_index++;
                }

                else if (uiImage01.localPosition.y == -12.0 && select_index < shop.ShopItems.Count - 1)
                {
                    select_index++;

                    for (int i = 3; i >= 0; i--)
                    {
                        ItemName[i].text = shop.ShopItems[select_index - i].GetItemName();
                        ItemPrice[i].text = shop.ShopItems[select_index - i].GetSell().ToString();
                    }
                }

                MainText.text = shop.ShopItems[select_index].GetItemDescription();
            }

            if (Input.GetKeyDown(KeyCode.Z))
            {
                Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                shop.selectedItem = shop.ShopItems[select_index];                
                buy_Count.gameObject.SetActive(true);
                count = 1;
                buy_Count_text.text = count.ToString("D2");
            }

            if (Input.GetKeyDown(KeyCode.X))
            {
                Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                ShopMainUIManager.isInputBlocked = false;
                Scene sceneToUnload = SceneManager.GetSceneByName(("ShopBuy_UIScene"));
                SceneManager.UnloadSceneAsync(sceneToUnload);
            }
        }
    }

    public void SceneUpdate()
    {

        if (shop == null || shop.ShopItems.Count == 0)
        {
            Debug.LogError("ShopInventory_CherrygroveCity 인스턴스를 찾을 수 없거나 ShopItems가 비어 있습니다.");
            return;
        }

        playerGold_text.text = Managers.Data.PlayerInfo.gold.ToString() + "$";

        for (int i =0; i < 4; i++)
        {
            ItemName[i].text = "";
            ItemPrice[i].text = "";
            ItemName[i].gameObject.SetActive(false);
            ItemPrice[i].gameObject.SetActive(false);
        }    

        if(shop.ShopItems.Count < 4)
        {
            for (int i = 0; i < shop.ShopItems.Count; i++)
            {
                ItemName[i].gameObject.SetActive(true);
                ItemPrice[i].gameObject.SetActive(true);
                ItemName[i].text = shop.ShopItems[i].GetItemName();
                ItemPrice[i].text = shop.ShopItems[i].GetSell().ToString();
            }
        }

        else
        {
            for (int i = 0; i < 4; i++)
            {
                ItemName[i].gameObject.SetActive(true);
                ItemPrice[i].gameObject.SetActive(true);
                ItemName[i].text = shop.ShopItems[i].GetItemName();
                ItemPrice[i].text = shop.ShopItems[i].GetSell().ToString();
            }
        }
    }
}
