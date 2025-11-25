[System.Serializable]
public class Items 
{
    string itemName;
    string itemDescription;
    ItemId itemId;
    int value;
    SkillId skillId;
    double catchrate;
    int count;
    bool isVisionMachine;
    float sell;
    float resell;

    public Items(string itemName, string itemDescription, ItemId itemId)
    {
        this.itemName = itemName;
        this.itemDescription = itemDescription;
        this.value = -1;
        this.itemId = itemId;
        this.skillId = SkillId.None;
        this.catchrate = -1;
        this.count = 1;
        this.isVisionMachine = false;
    }

    //포션 용 아이템
    public Items(string itemName, string itemDescription, int value, float sell, float resll, ItemId itemId)
    {
        this.itemName=itemName;
        this.itemDescription = itemDescription;
        this.value = value;
        this.itemId = itemId;
        this.skillId = SkillId.None;
        this.catchrate = -1;
        this.count = 1;
        this.sell = sell;
        this.resell = resll;
        this.isVisionMachine = false;
    }

    //비전머신/기술머신 용 아이템
    public Items(string itemName, string itemDescription, SkillId skillId, bool isVision, float sell, float resll, ItemId itemId)
    {
        this.itemName = itemName;
        this.itemDescription = itemDescription;
        this.value = -1;
        this.itemId = itemId;
        this.skillId = skillId;
        this.catchrate = -1;
        this.count = 1;
        this.sell = sell;
        this.resell = resll;
        this.isVisionMachine = isVision;
    }


    //몬스터볼 용 아이템
    public Items(string itemName, string itemDescription, double catchrate, float sell, float resll, ItemId itemId)
    {
        this.itemName = itemName;
        this.itemDescription = itemDescription;
        this.itemId = itemId;
        this.value = -1;
        this.skillId = SkillId.None;
        this.catchrate = catchrate;
        this.count = 1;
        this.sell = sell;
        this.resell = resll;
        this.isVisionMachine = false;
    }


    public string GetItemName() { return this.itemName; }
    public string GetItemDescription() { return this.itemDescription; }
    public ItemId GetItemId() { return this.itemId; }
    public int GetValue() { return this.value; }
    public SkillId GetSkillId() { return this.skillId; }
    public int GetCount() { return this.count; }
    public void SetCount(int count) { this.count = count; }

    public float GetSell() { return this.sell; }
    public void SetSell(float sell) { this.sell = sell; }

    public float GetResell() { return this.resell; }
    public void SetResell(float resell) { this.resell = resell; }

}
