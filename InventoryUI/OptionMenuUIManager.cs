using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class OptionMenuUIManager : MonoBehaviour
{
    public RectTransform uiImage01;

    public Text textSpeed, battleScene, battlestyle, sound, printing, menuAccount, frameMode;

    public float moveDistance = 16;

    int select_category = 0;
    

    // Start is called before the first frame update
    void Start()
    {
        var optionVal = Managers.Data.optionData;

        textSpeed.text = optionVal.textSpeed.ToString();

        battleScene.text = optionVal.battleScene.ToString();

        battlestyle.text = optionVal.battleStyle.ToString();

        sound.text = optionVal.battleSound.ToString();

        printing.text = optionVal.battlePrint.ToString();

        menuAccount.text = optionVal.battleMenuAccount.ToString();

        frameMode.text = ((int)optionVal.battleFrame).ToString();
    }

    // Update is called once per frame
    void Update()
    {
        // 위쪽 화살표 키가 눌리면 
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (uiImage01.localPosition.y < 52)
            {
                uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                select_category--;
            }
        }

        // 아래쪽 화살표 키가 눌리면 
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (uiImage01.localPosition.y > -60)
            {
                uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                select_category++;
            }
        }

        if(Input.GetKeyDown(KeyCode.LeftArrow))
        {
            var optionVal = Managers.Data.optionData;

            switch (select_category) 
            {
                case 0:
                    {
                        if(((int)optionVal.textSpeed) > 0)
                        {
                            optionVal.textSpeed--;
                            textSpeed.text = optionVal.textSpeed.ToString();

                            Managers.Data.optionData.textSpeed = optionVal.textSpeed;

                            Debug.Log(Managers.Data.optionData.textSpeed.ToString());
                        }
                    }
                    break;
                case 1:
                    {
                        optionVal.battleScene = !optionVal.battleScene;

                        battleScene.text = optionVal.battleScene.ToString();

                        Managers.Data.optionData.battleScene = optionVal.battleScene;

                        Debug.Log(Managers.Data.optionData.battleScene.ToString());

                    }
                    break;

                case 2:
                    {
                        if (((int)optionVal.battleStyle) > 0)
                        {
                            optionVal.battleStyle--;
                            battlestyle.text = optionVal.battleStyle.ToString();

                            Managers.Data.optionData.battleStyle = optionVal.battleStyle;

                            Debug.Log(Managers.Data.optionData.battleStyle.ToString());
                        }
                    }
                    break;

                case 3:
                    {              
                        if (((int)optionVal.battleSound) > 0)
                        {
                            optionVal.battleSound--;
                            sound.text = optionVal.battleSound.ToString();

                            Managers.Data.optionData.battleSound = optionVal.battleSound;

                            Debug.Log(Managers.Data.optionData.battleSound.ToString());
                        }
                    }
                    break;

                case 4:
                    {
                        if (((int)optionVal.battlePrint) > 0)
                        {
                            optionVal.battlePrint--;
                            textSpeed.text = optionVal.battlePrint.ToString();

                            Managers.Data.optionData.battlePrint = optionVal.battlePrint;

                            Debug.Log(Managers.Data.optionData.battlePrint.ToString());
                        }
                    }
                    break;

                case 5:
                    {
                        optionVal.battleMenuAccount = !optionVal.battleMenuAccount;

                        menuAccount.text = optionVal.battleMenuAccount.ToString();

                        Managers.Data.optionData.battleMenuAccount = optionVal.battleMenuAccount;

                        Debug.Log(Managers.Data.optionData.battleMenuAccount.ToString());
                    }
                    break;

                case 6:
                    {
                        
                        if (((int)optionVal.battleFrame) > 0)
                        {
                            optionVal.battleFrame--;
                            frameMode.text = ((int)optionVal.battleFrame).ToString();

                            Managers.Data.optionData.battleFrame = optionVal.battleFrame;

                            Debug.Log(Managers.Data.optionData.battleFrame.ToString());
                        }
                    }
                    break;
            }
        }    

        if(Input.GetKeyDown(KeyCode.RightArrow))
        {
            var optionVal = Managers.Data.optionData;

            switch (select_category)
            {
                case 0:
                    {
                        if (((int)optionVal.textSpeed) < ((int)TextSpeedType.MAX)-1)
                        {
                            optionVal.textSpeed++;
                            textSpeed.text = optionVal.textSpeed.ToString();

                            Managers.Data.optionData.textSpeed = optionVal.textSpeed;

                            Debug.Log(Managers.Data.optionData.textSpeed.ToString());
                        }
                    }
                    break;
                case 1:
                    {
                        optionVal.battleScene = !optionVal.battleScene;

                        battleScene.text = optionVal.battleScene.ToString();

                        Managers.Data.optionData.battleScene = optionVal.battleScene;

                        Debug.Log(Managers.Data.optionData.battleScene.ToString());

                    }
                    break;

                case 2:
                    {
                        if (((int)optionVal.battleStyle) < ((int)BattleStyleType.MAX)-1)
                        {
                            optionVal.battleStyle++;
                            battlestyle.text = optionVal.battleStyle.ToString();

                            Managers.Data.optionData.battleStyle = optionVal.battleStyle;

                            Debug.Log(Managers.Data.optionData.battleStyle.ToString());
                        }
                    }
                    break;

                case 3:
                    {
                        if (((int)optionVal.battleSound) < ((int)SoundType.MAX)-1)
                        {
                            optionVal.battleSound++;
                            sound.text = optionVal.battleSound.ToString();

                            Managers.Data.optionData.battleSound = optionVal.battleSound;

                            Debug.Log(Managers.Data.optionData.battleSound.ToString());
                        }
                    }
                    break;

                case 4:
                    {
                        if (((int)optionVal.battlePrint) < ((int)PrintType.MAX)-1)
                        {
                            optionVal.battlePrint++;
                            textSpeed.text = optionVal.battlePrint.ToString();

                            Managers.Data.optionData.battlePrint = optionVal.battlePrint;

                            Debug.Log(Managers.Data.optionData.battlePrint.ToString());
                        }
                    }
                    break;

                case 5:
                    {
                        optionVal.battleMenuAccount = !optionVal.battleMenuAccount;

                        menuAccount.text = optionVal.battleMenuAccount.ToString();

                        Managers.Data.optionData.battleMenuAccount = optionVal.battleMenuAccount;

                        Debug.Log(Managers.Data.optionData.battleMenuAccount.ToString());
                    }
                    break;

                case 6:
                    {

                        if (((int)optionVal.battleFrame) < ((int)FrameType.MAX)-1)
                        {
                            optionVal.battleFrame++;
                            frameMode.text = ((int)optionVal.battleFrame).ToString();

                            Managers.Data.optionData.battleFrame = optionVal.battleFrame;

                            Debug.Log(Managers.Data.optionData.battleFrame.ToString());
                        }
                    }
                    break;
            }
        }

        if (Input.GetKeyDown(KeyCode.Z))
        {
            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
            if (select_category == 7)
            {
                MenuManager.isInputBlocked = false;
                Scene sceneToUnload = SceneManager.GetSceneByName("OptionMenu_UIScene");
                SceneManager.UnloadSceneAsync(sceneToUnload);
            }
        }
    }
}
