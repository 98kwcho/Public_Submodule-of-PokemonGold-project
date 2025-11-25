using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopInventory_CherrygroveCity : MonoBehaviour
{
    public List<Items> ShopItems = new List<Items>();
    public Items selectedItem;

    public void Init()
    {
        if (ShopItems.Count == 0) 
        {
            PortionItemData ps1 = Managers.Data.portionItemData[ItemId.woundMedicine];
            ShopItems.Add(new Items(ps1.itemName, ps1.command, (int)ps1.value, ps1.sell, ps1.resell, ps1.itemId));

            PortionItemData ps2 = Managers.Data.portionItemData[ItemId.goodWoundMedicine];
            ShopItems.Add(new Items(ps2.itemName, ps2.command, (int)ps2.value, ps2.sell, ps2.resell, ps2.itemId));

            MonsterBallData ps3 = Managers.Data.monsterBallItemData[ItemId.monsterBall];
            ShopItems.Add(new Items(ps3.itemName, ps3.command, (double)ps3.catchRate, ps3.sell, ps3.resell, ps3.itemId));
        }
    }
}
