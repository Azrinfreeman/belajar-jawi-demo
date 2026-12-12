using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStartupController : MonoBehaviour
{
    public static GameStartupController instance;

    void Awake()
    {
        if (!instance)
        {
            instance = this;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        ApplyScoreAgain();
    }

    // Update is called once per frame
    void Update() { }

    // The demo keeps all progress on the device; this only repairs a negative trophy count.
    public void ApplyScoreAgain()
    {
        string key = "CURRENT_TROPHY_PLAYER_" + PlayerPrefs.GetInt("CurrentPlayerNo_");
        if (PlayerPrefs.GetInt(key) < 0)
        {
            PlayerPrefs.SetInt(key, 0);
        }
    }

    public void SaveNewPlayerName(string name, string id)
    {
        if (PlayerPrefs.GetInt("PlayerTotal") == 0)
        {
            PlayerPrefs.SetString("Player_0", name);
            PlayerPrefs.SetString("Playerid_0", id);
            PlayerPrefs.SetInt("PlayerTotal", PlayerPrefs.GetInt("PlayerTotal") + 1);
        }
        else if (PlayerPrefs.GetInt("PlayerTotal") > 0)
        {
            string str = PlayerPrefs.GetString("Player_" + PlayerPrefs.GetInt("PlayerTotal"));

            if (string.IsNullOrEmpty(str) == true)
            {
                Debug.Log("empty");
                PlayerPrefs.SetString("Player_" + PlayerPrefs.GetInt("PlayerTotal"), name);
                PlayerPrefs.SetString("Playerid_" + PlayerPrefs.GetInt("PlayerTotal"), id);
                PlayerPrefs.SetInt("PlayerTotal", PlayerPrefs.GetInt("PlayerTotal") + 1);
            }
            else
            {
                int newPlayerTotal = PlayerPrefs.GetInt("PlayerTotal") + 1;
                string str2 = PlayerPrefs.GetString("Player_" + 0);
                int a = 0;
                while (a < 100)
                {
                    str2 = PlayerPrefs.GetString("Player_" + a);
                    if (string.IsNullOrEmpty(str2))
                    {
                        Debug.Log("existing player");
                        PlayerPrefs.SetString("Player_" + a, name);
                        PlayerPrefs.SetString("Playerid_" + a, id);
                        PlayerPrefs.SetInt("PlayerTotal", PlayerPrefs.GetInt("PlayerTotal") + 1);
                        a = 101;
                    }
                    a++;
                }

            }
        }
    }

    public string returnPlayerName()
    {
        return PlayerPrefs.GetString("Player_");
    }

    public void SetAsCurrentPlayer(string name, string id)
    {
        PlayerPrefs.SetString("CurrentPlayer_", name);
        PlayerPrefs.SetString("CurrentPlayerid_", id);
        PlayerPrefs.SetInt("CurrentPlayerNo_", PlayerPrefs.GetInt("PlayerTotal") - 1);
    }
}
