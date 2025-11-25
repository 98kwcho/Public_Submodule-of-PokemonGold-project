using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class PCDeposit_UIManager : MonoBehaviour
{
    public static int index = 0;
    public static List<int> pokemon_serial = new List<int>();

    public RectTransform uiImage01;

    public Text lvText;
    public Text PokeName;
    public Text[] BoxPokemons;

    public Image femaleMark;
    public Image isShinyMark;
    public MonRenderer_PCdeposit monRenderer_PC;

    int pointing = 0;
    float moveDistance = 16f;

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < Managers.Data.PlayerInfo.pokemonListTest.Count; i++)
        {
            if (Managers.Data.PlayerInfo.pokemonListTest[i] != -1 )
            {
                pokemon_serial.Add(Managers.Data.PlayerInfo.pokemonListTest[i]);
            }
        }

        SceneUpdate();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
            PCMain_UIManager.isInputBlocked = false;
            Scene sceneToUnload = SceneManager.GetSceneByName(("PCDeposit_UIScene"));
            SceneManager.UnloadSceneAsync(sceneToUnload);
        }

        if (Input.GetKeyUp(KeyCode.X))
        {
            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
            PCMain_UIManager.isInputBlocked = false;
            Scene sceneToUnload = SceneManager.GetSceneByName(("PCDeposit_UIScene"));
            SceneManager.UnloadSceneAsync(sceneToUnload);
        }

        if (Input.GetKeyUp(KeyCode.UpArrow))
        {
            if (uiImage01.localPosition.y < 39 && pokemon_serial.Count != 0)
            {
                if (pokemon_serial.Count < 5 && uiImage01.localPosition.y == 39 - (16 * (pokemon_serial.Count)))
                {
                    index = pokemon_serial.Count - 1;
                    uiImage01.localPosition += new Vector3(0, moveDistance, 0);

                    SceneUpdate();
                    monRenderer_PC.init();
                }

                else
                {
                    if (index == -100)
                        index = pokemon_serial.Count;
                    uiImage01.localPosition += new Vector3(0, moveDistance, 0);
                    index--;
                    Debug.Log(index);


                    SceneUpdate();
                    monRenderer_PC.init();
                }
            }

            else if (uiImage01.localPosition.y == 39 && pointing > 0)
            {
                pointing--;
                index--;

                SceneUpdate();
                monRenderer_PC.init();
            }
        }

        if (Input.GetKeyUp(KeyCode.DownArrow))
        {
            if (uiImage01.localPosition.y > -25)
            {
                if (pokemon_serial.Count < 5)
                {
                    if (pokemon_serial.Count == 0)
                    {
                        uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 39, 0);
                        index = -100;
                    }

                    else if (uiImage01.localPosition.y <= 39 - (16 * (pokemon_serial.Count - 1)))
                    {
                        uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 39 - (16 * pokemon_serial.Count), 0);
                        index = -100;
                        Debug.Log(index);
                    }

                    else
                    {
                        uiImage01.localPosition += new Vector3(0, -moveDistance, 0);
                        index++;

                        SceneUpdate();
                        monRenderer_PC.init();
                    }
                }

                else
                {
                    if (uiImage01.localPosition.y == -25 && pointing + 4 < pokemon_serial.Count - 1)
                    {
                        pointing++;
                        index++;

                        SceneUpdate();
                        monRenderer_PC.init();
                    }

                    else
                    {
                        uiImage01.localPosition += new Vector3(0, -moveDistance, 0);

                        if (uiImage01.localPosition.y == -25)
                        {
                            index = -100;
                        }

                        else
                        {
                            index++;
                            SceneUpdate();
                            monRenderer_PC.init();
                        }
                    }
                }

            }
        }

        if (Input.GetKeyUp(KeyCode.Z))
        {
            Managers.Sound.PlayEffectSound("Sound/Battle/SFX_PRESS_AB");
            if (index == -100)
            {
                index = 0;
                PCMain_UIManager.isInputBlocked = false;
                Scene sceneToUnload = SceneManager.GetSceneByName(("PCDeposit_UIScene"));
                SceneManager.UnloadSceneAsync(sceneToUnload);
            }

            else
            {
                Utils.AddPcPokemon(pokemon_serial[index]);

                for (int i = 0; i < 6; i++)
                {
                    if (Managers.Data.PlayerInfo.pokemonListTest[i] == pokemon_serial[index])
                    {
                        Managers.Data.PlayerInfo.pokemonListTest[i] = -1;
                        break;
                    }
                }

                for (int i = 0; i < pokemon_serial.Count; i++)
                {
                    if (i == index)
                        pokemon_serial.RemoveAt(i);
                }

                index = 0;
                uiImage01.localPosition = new Vector3(uiImage01.localPosition.x, 39, 0);

                SceneUpdate();
                monRenderer_PC.init();
            }
        }
    }

    public void SceneUpdate()
    {
        lvText.text = "";
        PokeName.text = "";

        for (int i = 0; i < 5; i++)
        {
            BoxPokemons[i].text = "";
        }

        if (pokemon_serial.Count > 0 && index != -100)
        {
            lvText.text = Managers.Data.poketmonData[pokemon_serial[index]].level.ToString();
            PokeName.text = Managers.Data.poketmonData[pokemon_serial[index]].pokemonId.ToString();

            if (pokemon_serial.Count < 5)
            {
                for (int i = 0; i <= pokemon_serial.Count; i++)
                {
                    if (i == pokemon_serial.Count)
                        BoxPokemons[i].text = "CANCEL";

                    else
                        BoxPokemons[i].text = Managers.Data.poketmonData[pokemon_serial[pointing + i]].pokemonId.ToString();
                }
            }

            else
            {
                for (int i = 0; i < 5; i++)
                {
                    BoxPokemons[i].text = Managers.Data.poketmonData[pokemon_serial[pointing + i]].pokemonId.ToString();
                }
            }
        }
    }
}
