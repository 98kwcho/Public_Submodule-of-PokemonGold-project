using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopMainUIManager : MonoBehaviour
{
    public static bool isInputBlocked = false;
    public RectTransform uiImage01;
    public GameObject canvas;

    public float moveDistance = 16.0f;
    int select_index;
    

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isInputBlocked)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {

            if(uiImage01.localPosition.y < 12)
            {
                uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                select_index--;
            }
        }

        if(Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (uiImage01.localPosition.y > -20)
            {
                uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                select_index++;
            }
        }

        if(Input.GetKeyDown(KeyCode.Z))
        {
            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
            switch (select_index) 
            {
                // 물건 구매
                case 0:
                    {
                        Load("ShopBuy_UIScene");
                        isInputBlocked = true;
                    }
                    break;

                // 물건 판매
                case 1:
                    {
                        Load("ShopSell_UIScene");
                        isInputBlocked = true;
                    }
                    break;

                // 상점 나가기
                case 2:
                    {
                        canvas.SetActive(false);
                        Player.Instance.SetInteractionState(true);
                        Destroy(this.gameObject);
                    }
                    break;
            }
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
            canvas.SetActive(false);
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
            canvas.SetActive(false);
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
