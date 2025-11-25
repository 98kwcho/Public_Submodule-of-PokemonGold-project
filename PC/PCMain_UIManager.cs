using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PCMain_UIManager : MonoBehaviour
{
    public static bool isInputBlocked = false;

    public RectTransform uiImage01;
    public GameObject canvas;

    float moveDistance = 16f;
    int index = 0;

    private void Start()
    {
        //// 테스트를 위한 포켓몬 리스트
        //Inventory_Pokemon.Instance.TestAddPokemon();    /*(PokemonId.Chikorita);*/
        //Utils.AddPcPokemon(152);
        //Inventory_Pokemon.Instance.TestAddPokemon2();    /*(PokemonId.Cyndaquil);*/
        //Utils.AddPcPokemon(155);
        //Inventory_Pokemon.Instance.TestAddPokemon3();    /*(PokemonId.Totodile);*/
        //Utils.AddPcPokemon(158);

    }

    void Update()
    {
        if(isInputBlocked)
        {
            return;
        }

        if(Input.GetKeyDown(KeyCode.UpArrow))
        {
            if(uiImage01.localPosition.y < 52 ) 
            {
                uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                index--;
            }
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if(uiImage01.localPosition.y > -12 )
            {
                uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                index++;
            }
        }

        if(Input.GetKeyDown(KeyCode.Z))
        {
            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
            switch (index)
            {
                case 0:
                    {
                        Load("PCWithdraw_UIScene");
                        isInputBlocked = true;
                    }
                    break;

                case 1:
                    {
                        Load("PCDeposit_UIScene");
                        isInputBlocked = true;
                    }
                    break;

                case 2:
                    {
                        Load("PCChangeBox_UIScene");
                        isInputBlocked = true;
                    }
                    break;

                case 3:
                    {
                        Load("PCMove_UIScene");
                        isInputBlocked = true;
                    }
                    break;

                case 4:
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
