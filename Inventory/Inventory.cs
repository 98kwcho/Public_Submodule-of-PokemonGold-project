using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    // 싱글톤 인스턴스
    private static Inventory _instance;

    public enum BackPackUIState
    {
        Unknown = 0,
        BackPack = 1,
        PokemonGive,
        ETC
    }

    // 외부에서 접근할 수 있는 프로퍼티
    public static Inventory Instance
    {
        get
        {
            if (_instance == null)
            {
                // 인스턴스가 없으면 찾고, 없으면 새로 생성
                _instance = FindObjectOfType<Inventory>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("Inventory");
                    _instance = go.AddComponent<Inventory>();
                    DontDestroyOnLoad(go);
                }
            }
            return _instance;
        }
    }

    // 아이템 목록들
    public List<Items> PotionItems = new List<Items>();
    public List<Items> BallItems = new List<Items>();
    public List<Items> KeyItems = new List<Items>();
    public List<Items> TMItems = new List<Items>();
    public List<List<Items>> Items = new List<List<Items>>();
    public Items selectedItem;
    public BackPackUIState currentState;

    // 임시 플레이어 돈
    public int player_gold = 1000;

    // 생성자를 private으로 설정해 외부에서 인스턴스 생성 차단
    private Inventory() { }

    private void Awake()
    {
        // 인스턴스 중복을 방지
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 아이템 리스트 초기화
        Items.Add(PotionItems);
        Items.Add(BallItems);
        Items.Add(KeyItems);
        Items.Add(TMItems);
    }

    // 포션 아이템 추가/제거
    public void AddPotion(Items item)
    {
        for(int i = 0; i < PotionItems.Count; i++)
        {
            if (PotionItems[i].GetItemId().Equals(item.GetItemId()))
            {
                PotionItems[i].SetCount(PotionItems[i].GetCount() + 1);
                return;
            }
        }

        PotionItems.Add(item);
    }

    public void RemovePotion(string itemName)
    {
        for (int i = 0; i < PotionItems.Count; i++)
        {
            if (PotionItems[i].GetItemName().Equals(itemName))
            {
                PotionItems[i].SetCount(PotionItems[i].GetCount() - 1);

                if (PotionItems[i].GetCount() <= 0 )
                {
                    PotionItems.Remove(PotionItems[i]);
                }
                break;
            }
        }
    }

    // 볼 아이템 추가/제거
    public void AddBall(Items item)
    {
        for (int i = 0; i < BallItems.Count; i++)
        {
            if (BallItems[i].GetItemId().Equals(item.GetItemId()))
            {
                BallItems[i].SetCount(BallItems[i].GetCount() + 1);
                return;
            }
        }

        BallItems.Add(item);
    }

    public void RemoveBall(string itemName)
    {
        for (int i = 0; i < BallItems.Count; i++)
        {
            if (BallItems[i].GetItemName().Equals(itemName))
            {
                BallItems[i].SetCount(BallItems[i].GetCount() - 1);

                if (BallItems[i].GetCount() <= 0)
                {
                    BallItems.Remove(BallItems[i]);
                }
                break;
            }
        }
    }

    // 키 아이템 추가/제거
    public void AddKeyItem(Items item)
    {
        for (int i = 0; i < KeyItems.Count; i++)
        {
            if (KeyItems[i].GetItemId().Equals(item.GetItemId()))
            {
                KeyItems[i].SetCount(KeyItems[i].GetCount() + 1);
                return;
            }
        }

        KeyItems.Add(item);
    }

    public void RemoveKeyItem(string itemName)
    {
        for (int i = 0; i < KeyItems.Count; i++)
        {
            if (KeyItems[i].GetItemName().Equals(itemName))
            {
                KeyItems[i].SetCount(KeyItems[i].GetCount() - 1);

                if (KeyItems[i].GetCount() <= 0)
                {
                    KeyItems.Remove(KeyItems[i]);
                }
                break;

            }
        }
    }

    // TM 아이템 추가/제거
    public void AddTMItem(Items item)
    {
        for (int i = 0; i < TMItems.Count; i++)
        {
            if (TMItems[i].GetItemId().Equals(item.GetItemId()))
            {
                TMItems[i].SetCount(TMItems[i].GetCount() + 1);
                return;
            }
        }

        TMItems.Add(item);

        TMItems.Sort((x, y) => x.GetSkillId().CompareTo(y.GetSkillId()));
    }

    public void RemoveTMItem(string itemName)
    {
        for (int i = 0; i < TMItems.Count; i++)
        {
            if (TMItems[i].GetItemName().Equals(itemName))
            {
                TMItems[i].SetCount(TMItems[i].GetCount() - 1);

                if (TMItems[i].GetCount() <= 0)
                {
                    TMItems.Remove(TMItems[i]);
                }
                break;
            }
        }
    }

}
