using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInputController : MonoBehaviour
{
    public TMP_InputField textInput;

    public Button btnSubmit;
    // Start is called before the first frame update
    void Start()
    {
        textInput = transform.Find("content").transform.GetChild(0).transform.GetChild(1).GetComponent<TMP_InputField>();
        btnSubmit = GameObject.Find("BtnConfirm").GetComponent<Button>();
        if (PlayerPrefs.GetInt("FirstTime") == 1)
        {
            transform.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
    IEnumerator submit()
    {
        DateTime theTime = DateTime.Now;
        string time = theTime.ToString("HHmmssyy");

        string fullname = textInput.text;

        GetComponent<Animator>().Play("dismiss");
        GameStartupController.instance.SaveNewPlayerName(fullname, time);
        GameStartupController.instance.SetAsCurrentPlayer(fullname, time);

        PlayerPrefs.SetInt("FirstTime", 1);
        //GameStartupController.instance.ApplyScoreAgain();

        textInput.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "*Valid Name";
        textInput.transform.GetChild(1).GetComponent<TextMeshProUGUI>().color = Color.green;

        btnSubmit.onClick.RemoveAllListeners();
        CurrentPlayerName.instance.ApplyName();

        GameStartupController.instance.ApplyScoreAgain();
        yield return null;
    }

    public void SubmitName()
    {
        if (!String.IsNullOrEmpty(textInput.text))
        {
            StartCoroutine(submit());
        }
        else
        {
            textInput.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = "*Masukkan nama";
            textInput.transform.GetChild(1).GetComponent<TextMeshProUGUI>().color = Color.white;
        }

    }

    public void DisableGameObject()
    {
        transform.gameObject.SetActive(false);
    }
}
