using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ShopSell_UIManager : MonoBehaviour
{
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
    
    List<PossessionItemData> sellitemList = new List<PossessionItemData>();
    PossessionItemData selecteditem;

    int select_index = 0;
    int select_category = 0;
    int count = 1;
    int MaxCount = 0;
    int totalprice = 0;
    // Start is called before the first frame update
    void Start()
    {
        for(int i = 0; i < Managers.Data.PlayerInfo.itemList.Count; i++) 
        {
            if (i != 2)
            {
                var innerList = Managers.Data.PlayerInfo.itemList[i];

                for(int j = 0; j < innerList.Count; j++) 
                {
                    sellitemList.Add(innerList[j]);
                }
            }
        }

        SceneUpdate();
    }

    // Update is called once per frame
    void Update()
    {
        if (buy_Count.gameObject.activeSelf)
        {
            if(MaxCount == 0)
            {
                for(int i = 0; i < Managers.Data.PlayerInfo.itemList.Count; i++)
                {
                    var innerList = Managers.Data.PlayerInfo.itemList[i];

                    for(int j = 0; j < innerList.Count; j++)
                    {
                        if (innerList[j].Equals(selecteditem))
                        {
                            MaxCount = innerList[j].count;
                        }
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                selecteditem = null;

                buy_Count.gameObject.SetActive(false);
            }

            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                if (count == 1)
                {
                    count = MaxCount;
                }
                else
                {
                    count--;
                }

                buy_Count_text.text = count.ToString("D2");
            }

            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                if (count == MaxCount)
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
                Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                selecteditem = null;

                buy_Count.gameObject.SetActive(false);
            }
        }

        else if (final_choice.gameObject.activeSelf)
        {

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                selecteditem = null;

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
                    totalprice = count * (int)selecteditem.resell;

                   for (int j = 0; j < count; j++)
                    {
                        var itemId = selecteditem.itemId;

                        if (Managers.Data.portionItemData.ContainsKey(itemId))
                        {
                            PortionItemData potion = Managers.Data.portionItemData[itemId];

                            var innerList = Managers.Data.PlayerInfo.itemList[0];

                            for (int i = 0; i < innerList.Count; i++)
                            {
                                if (innerList[i].itemId.Equals(itemId))
                                {
                                    if (innerList[i].count == 1)
                                    {
                                        sellitemList.Remove(selecteditem);
                                        innerList.Remove(selecteditem);
                                    }
                                    else
                                        innerList[i].count--;
                                }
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
                                    if (innerList[i].count == 1)
                                    {
                                        sellitemList.Remove(selecteditem);
                                        innerList.Remove(selecteditem);
                                    }
                                    else
                                        innerList[i].count--;
                                }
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
                                    if (innerList[i].count == 1)
                                    {
                                        sellitemList.Remove(selecteditem);
                                        innerList.Remove(selecteditem);
                                    }
                                    else
                                        innerList[i].count--;
                                }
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
                                    if (innerList[i].count == 1)
                                    {
                                        sellitemList.Remove(selecteditem);
                                        innerList.Remove(selecteditem);
                                    }
                                    else
                                        innerList[i].count--;
                                }
                            }                        
                        }
                    }

                    Managers.Data.PlayerInfo.gold = Managers.Data.PlayerInfo.gold + totalprice;

                    selecteditem = null;
                    totalprice = 0;
                    final_choice.gameObject.SetActive(false);

                    SceneUpdate();
                }

                else
                {
                    selecteditem = null;

                    final_choice.gameObject.SetActive(false);
                }
            }

            if (Input.GetKeyDown(KeyCode.X))
            {
                Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                selecteditem = null;

                final_choice.gameObject.SetActive(false);
            }
        }

        else
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                ShopMainUIManager.isInputBlocked = false;
                Scene sceneToUnload = SceneManager.GetSceneByName(("ShopBuy_UIScene"));
                SceneManager.UnloadSceneAsync(sceneToUnload);
            }

            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                if(sellitemList.Count < 4)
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
                            ItemName[i].text = sellitemList[select_index + i].itemName;
                            ItemPrice[i].text = sellitemList[select_index + i].resell.ToString();
                        }
                    }
                }

                else
                {
                    if (uiImage01.localPosition.y < 36)
                    {
                        uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                        select_index--;
                    }

                    else if (uiImage01.localPosition.y == 36 && select_index > 0)
                    {
                        select_index--;

                        for (int i = 0; i < 4; i++)
                        {
                            ItemName[i].text = sellitemList[select_index + i].itemName;
                            ItemPrice[i].text = sellitemList[select_index + i].resell.ToString();
                        }
                    }
                }

               

                MainText.text = sellitemList[select_index].itemDescription;
            }

            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                if(sellitemList.Count < 4 )
                {
                    if (uiImage01.localPosition.y > 36 - (moveDistance * sellitemList.Count - 1))
                    {
                        uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                        select_index++;
                    }
                }
                
                else
                {
                    if (uiImage01.localPosition.y > -12)
                    {
                        uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                        select_index++;
                    }

                    else if (uiImage01.localPosition.y == -12.0 && select_index < sellitemList.Count - 1)
                    {
                        select_index++;

                        for (int i = 3; i >= 0; i--)
                        {
                            ItemName[i].text = sellitemList[select_index - i].itemName;
                            ItemPrice[i].text = sellitemList[select_index - i].resell.ToString();
                        }
                    }

                }

                MainText.text = sellitemList[select_index].itemDescription;
            }

            if (Input.GetKeyDown(KeyCode.Z))
            {
                Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                selecteditem = sellitemList[select_index];
                buy_Count.gameObject.SetActive(true);
                buy_Count_text.text = count.ToString("D2");
            }

            if (Input.GetKeyDown(KeyCode.X))
            {
                Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
                ShopMainUIManager.isInputBlocked = false;
                Scene sceneToUnload = SceneManager.GetSceneByName(("ShopSell_UIScene"));
                SceneManager.UnloadSceneAsync(sceneToUnload);
            }
        }
    }

    public void SceneUpdate()
    {
        MainText.text = "";

        for (int i = 0; i < 4; i++)
        {
            ItemName[i].text = "";
            ItemPrice[i].text = "";
            ItemName[i].gameObject.SetActive(false);
            ItemPrice[i].gameObject.SetActive(false);
        }

        playerGold_text.text = Managers.Data.PlayerInfo.gold.ToString() + "$";

        if (sellitemList.Count < 4)
        {
            for (int i = 0; i < sellitemList.Count; i++)
            {
                ItemName[i].gameObject.SetActive(true);
                ItemPrice[i].gameObject.SetActive(true);
                ItemName[i].text = sellitemList[i].itemName;
                ItemPrice[i].text = sellitemList[i].resell.ToString();
            }
        }

        else
        {
            for (int i = 0; i < 4; i++)
            {
                ItemName[i].gameObject.SetActive(true);
                ItemPrice[i].gameObject.SetActive(true);
                ItemName[i].text = sellitemList[i].itemName;
                ItemPrice[i].text = sellitemList[i].resell.ToString();
            }
        }

        MainText.text = sellitemList[select_index].itemDescription;
    }

}
