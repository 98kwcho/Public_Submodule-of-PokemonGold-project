using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextDisplayManager
{
    private List<Sprite> fontSprites; // 각 문자를 위한 스프라이트 리스트
    private GameObject characterPrefab; // UI Image 프리팹 (문자를 담을 오브젝트)
    private Transform parentTransform; // 캐릭터들이 배치될 부모 오브젝트 

    // 클래스 생성자
    public TextDisplayManager(List<Sprite> fontSprites, GameObject characterPrefab, Transform parentTransform)
    {
        this.fontSprites = fontSprites;
        this.characterPrefab = characterPrefab;
        this.parentTransform = parentTransform;
    }

    // 문자에 해당하는 스프라이트를 반환하는 함수
    public Sprite GetSpriteForChar(char c)
    {
        int asciiValue = (int)c;

        // 공백의 경우 처리
        if(asciiValue == 32)
        {
            int index = asciiValue + 26;
            return fontSprites[index];
        }

        // '!'의 경우 처리
        if (asciiValue == 33)
        {
            int index = asciiValue + 70;
            return fontSprites[index];
        }

        // ','의 경우 처리
        if (asciiValue == 44)
        {
            int index = asciiValue + 72;
            return fontSprites[index];
        }

        // '.'의 경우 처리
        if (asciiValue == 46)
        {
            int index = asciiValue + 58;
            return fontSprites[index];
        }

        // 숫자('0' ~ '9')의 경우 처리
        if (asciiValue >= 48 && asciiValue <= 57) // 'A' ~ 'Z'
        {
            int index = asciiValue + 70; // 'A'가 리스트의 첫 번째에 대응됨
            return fontSprites[index];
        }


        // '?'의 경우 처리
        if (asciiValue == 63)
        {
            int index = asciiValue + 39;
            return fontSprites[index];
        }

        // 알파벳 대문자('A' ~ 'Z')의 경우 처리
        if (asciiValue >= 65 && asciiValue <= 90) // 'A' ~ 'Z'
        {
            int index = asciiValue - 65; // 'A'가 리스트의 첫 번째에 대응됨
            return fontSprites[index];
        }

        // 알파벳 소문자('a' ~ 'z')의 경우 처리
        if (asciiValue >= 97 && asciiValue <= 122)
        {
            int index = asciiValue - 65; // 'a'가 리스트의 첫 번째에 대응됨
            return fontSprites[index];
        }

        return null; // 해당하는 문자의 스프라이트가 없을 경우
    }

    // 첫문자의 포지션과 문자열을 받아서 해당 문자열을 이미지로 변환해 출력하는 함수
    public void DisplayText(string text, int indexNum, Vector3 vec)
    {
        int textNum = 0;

        // 기존에 생성된 문자 이미지를 삭제
        foreach (Transform child in parentTransform.GetChild(indexNum))
        {
            GameObject.Destroy(child.gameObject);
        }

        // 입력된 문자열을 하나씩 처리
        foreach (char c in text)
        {
            GameObject newChar = GameObject.Instantiate(characterPrefab, parentTransform.GetChild(indexNum));
            newChar.transform.localPosition = new Vector3(vec.x + 7.3f * (float)textNum, 0, 0);
            Image imageComponent = newChar.GetComponent<Image>();

            // 문자를 스프라이트로 변환하는 함수 호출
            Sprite characterSprite = GetSpriteForChar(c);

            if (characterSprite != null)
            {
                imageComponent.sprite = characterSprite; // 해당 문자의 스프라이트 설정
            }

            textNum++;
        }
    }

    // 기존에 생성된 문자 이미지를 삭제
    public void DestroyText(int indexNum)
    {
        // 해당 인덱스의 모든 자식 오브젝트를 삭제
        foreach (Transform child in parentTransform.GetChild(indexNum))
        {
            GameObject.Destroy(child.gameObject);
        }
    }
}
