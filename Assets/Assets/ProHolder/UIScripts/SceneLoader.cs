using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader instance;

    public TMP_InputField userName;
    public string _nameUser;

    public TextMeshProUGUI warningText;

    private void Awake()
    {
        if(instance == null) 
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        
    }
    public void LoadingScene(string sceneName)
    {
        if (string.IsNullOrEmpty(userName.text))
        {

            warningText.text = "Please enter a username!";
            return;
        }
        else 
        {
            SceneManager.LoadScene("Game Scene");
            _nameUser = userName.text;
        }
             
    }
}
