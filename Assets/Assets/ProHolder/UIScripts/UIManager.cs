using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI userNameText;

    private void OnEnable()
    {
        userNameText.text = SceneLoader.instance._nameUser;
    }
}


