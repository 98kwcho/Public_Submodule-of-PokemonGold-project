using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Inventory_Pokemon : MonoBehaviour
{

    private static Inventory_Pokemon _instance;

    public enum PokemonUIState
    { 
        Unknown = 0,
        Pokemon = 1,
        BackPack_Use,
        BackPack_Give,
        BackPack_Use_TM,
        BackPack_Give_TM,
        Switch,
        ETC
    }

    // 외부에서 접근할 수 있는 프로퍼티
    public static Inventory_Pokemon Instance
    {
        get
        {
            if (_instance == null)
            {
                // 인스턴스가 없으면 찾고, 없으면 새로 생성
                _instance = FindObjectOfType<Inventory_Pokemon>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("Inventory_Pokemon");
                    _instance = go.AddComponent<Inventory_Pokemon>();
                    DontDestroyOnLoad(go);
                }
            }
            return _instance;
        }
    }

    public List<MonBase>playerMonBaseList = new List<MonBase>();
    public PokemonUIState currentState;
    public MonBase selectedMonBase;
    public MonBase switchMonBase; // switch 시에 선택된 MonBase와 자리를 바꿀 MonBase


    // 생성자를 private으로 설정해 외부에서 인스턴스 생성 차단
    private Inventory_Pokemon() { }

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

    }

    public void AddPokemon(int serialNum)
    {
        GameObject newPokemonGO = new GameObject("Pokemon_" + serialNum);
        MonBase newPokemon = newPokemonGO.AddComponent<MonBase>();

        playerMonBaseList.Add(newPokemon);

    }

    public void TestAddPokemon()
    {
        // 새로운 Pokemon GameObject 생성
        GameObject newPokemonGO = new GameObject("TestPokemon");

        // MonBase 컴포넌트 추가
        MonBase testPokemon = newPokemonGO.AddComponent<MonBase>();

        // 테스트 데이터 설정
        testPokemon.serialNo = 152;
        testPokemon.lv = 10;
        testPokemon.exp = 500;
        testPokemon.expMax = 1000;
        testPokemon.isShiny = false;
        testPokemon.isDown = false;
        testPokemon.monName = "TestMon";
        testPokemon.description = "This is a test Pokemon.";

        testPokemon.itemID = ItemId.clearBell; 
        testPokemon.MonGender = Gender.M;  
        testPokemon.skillList = new List<SkillInfo>()
        {
            new SkillInfo() { skillId = SkillId.Tackle, pp = 10, maxPP = 10 },
            new SkillInfo() { skillId  = SkillId.Growl, pp = 5, maxPP = 5 }
        };

        testPokemon.statIV = new List<short>() { 10, 10, 10, 10, 10, 10 };  // 개체값 설정
        testPokemon.statEV = new List<ushort>() { 100, 100, 100, 100, 100, 100 };  // 노력치 설정
        testPokemon.statResult = new List<short>() { 50, 50, 50, 50, 50, 50 };  // 최종 능력치
        testPokemon.hpCurrent = 10;
        testPokemon.battleRank = new List<sbyte>() { 0, 0, 0, 0, 0, 0 };  // 초기 배틀 랭크 설정
        testPokemon.debuff1 = null;
        testPokemon.debuff2 = null;
        testPokemon.debuff3List = null;

        // Dictionary 관련 데이터
        testPokemon.monID = PokemonId.Chikorita;  // 예: Bulbasaur로 설정
        testPokemon.statBase = new List<short>() { 45, 49, 49, 65, 65, 45 };  // 예: Bulbasaur의 종족값
        testPokemon.catchRate = 45.0f;
        testPokemon.division = "Seed";
        testPokemon.monType = new List<TypeId>() { TypeId.Grass, TypeId.Poison};

        testPokemon.SaveData(152);
    }

    public void TestAddPokemon2()
    {
        // 새로운 Pokemon GameObject 생성
        GameObject newPokemonGO = new GameObject("TestPokemon2");

        // MonBase 컴포넌트 추가
        MonBase testPokemon = newPokemonGO.AddComponent<MonBase>();

        // 테스트 데이터 설정
        testPokemon.serialNo = 155;
        testPokemon.lv = 10;
        testPokemon.exp = 500;
        testPokemon.expMax = 1000;
        testPokemon.isShiny = false;
        testPokemon.isDown = false;
        testPokemon.monName = "Test2";
        testPokemon.description = "This is a test2 Pokemon.";

        testPokemon.itemID = ItemId.woundMedicine;
        testPokemon.MonGender = Gender.M;
        testPokemon.skillList = new List<SkillInfo>()
        {
            new SkillInfo() { skillId = SkillId.Tackle, pp = 10, maxPP = 10 },
            new SkillInfo() { skillId  = SkillId.Growl, pp = 5, maxPP = 5 }
        };

        testPokemon.statIV = new List<short>() { 10, 10, 10, 10, 10, 10 };  // 개체값 설정
        testPokemon.statEV = new List<ushort>() { 100, 100, 100, 100, 100, 100 };  // 노력치 설정
        testPokemon.statResult = new List<short>() { 50, 50, 50, 50, 50, 50 };  // 최종 능력치
        testPokemon.hpCurrent = 10;
        testPokemon.battleRank = new List<sbyte>() { 0, 0, 0, 0, 0, 0 };  // 초기 배틀 랭크 설정
        testPokemon.debuff1 = null;
        testPokemon.debuff2 = null;
        testPokemon.debuff3List = null;

        // Dictionary 관련 데이터
        testPokemon.monID = PokemonId.Cyndaquil;  // 예: Bulbasaur로 설정
        testPokemon.statBase = new List<short>() { 45, 49, 49, 65, 65, 45 };  // 예: Bulbasaur의 종족값
        testPokemon.catchRate = 45.0f;
        testPokemon.division = "Seed";
        testPokemon.monType = new List<TypeId>() { TypeId.Fire };

        Debug.Log("Test MonBase object created with sample data.");

        testPokemon.SaveData(155);
    }
    public void TestAddPokemon3()
    {
        // 새로운 Pokemon GameObject 생성
        GameObject newPokemonGO = new GameObject("TestPokemon3");

        // MonBase 컴포넌트 추가
        MonBase testPokemon = newPokemonGO.AddComponent<MonBase>();

        // 테스트 데이터 설정
        testPokemon.serialNo = 158;
        testPokemon.lv = 10;
        testPokemon.exp = 500;
        testPokemon.expMax = 1000;
        testPokemon.isShiny = false;
        testPokemon.isDown = false;
        testPokemon.monName = "Test3";
        testPokemon.description = "This is a test3 Pokemon.";

        testPokemon.itemID = ItemId.woundMedicine;
        testPokemon.MonGender = Gender.M;
        testPokemon.skillList = new List<SkillInfo>()
        {
            new SkillInfo() { skillId = SkillId.Tackle, pp = 10, maxPP = 10 },
            new SkillInfo() { skillId  = SkillId.Growl, pp = 5, maxPP = 5 }
        };

        testPokemon.statIV = new List<short>() { 10, 10, 10, 10, 10, 10 };  // 개체값 설정
        testPokemon.statEV = new List<ushort>() { 100, 100, 100, 100, 100, 100 };  // 노력치 설정
        testPokemon.statResult = new List<short>() { 50, 50, 50, 50, 50, 50 };  // 최종 능력치
        testPokemon.hpCurrent = testPokemon.statResult[(int)StatType.HP];
        testPokemon.battleRank = new List<sbyte>() { 0, 0, 0, 0, 0, 0 };  // 초기 배틀 랭크 설정
        testPokemon.debuff1 = null;
        testPokemon.debuff2 = null;
        testPokemon.debuff3List = null;

        // Dictionary 관련 데이터
        testPokemon.monID = PokemonId.Totodile;  // 예: Bulbasaur로 설정
        testPokemon.statBase = new List<short>() { 45, 49, 49, 65, 65, 45 };  // 예: Bulbasaur의 종족값
        testPokemon.catchRate = 45.0f;
        testPokemon.division = "Seed";
        testPokemon.monType = new List<TypeId>() { TypeId.Water };

        Debug.Log("Test MonBase object created with sample data.");

        testPokemon.SaveData(158);
;
    }

    public void RemovePokemon(int serialNum)
    {
        for(int i = 0; i < playerMonBaseList.Count; i++) 
        {
            if (playerMonBaseList[i].serialNo.Equals(serialNum))
            {
                playerMonBaseList.Remove(playerMonBaseList[i]);
            }
        }
    }

}
