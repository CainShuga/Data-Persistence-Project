using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif


public class MenuUIHandler : MonoBehaviour
    {
    public TMP_InputField playerInputField;
    public TMP_Text placeholderText;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartNew()
    {
        InputName();

        if (playerInputField.text != "") 
        {
            SceneManager.LoadScene(1);
        }
    }

    public void ReturnToMenu()
    {           
        {
            SceneManager.LoadScene(0);
        }
    }

    public void Exit()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    // CUSTOM METHODS BELOW

    // Calls the text that users input in the Input Field
    private void InputName()
    {
        if (playerInputField.text != "")
        {
            MainManager.Instance.playerName = playerInputField.text;
        }
        else if (playerInputField.text == "")
        {
            placeholderText.text = "You must enter a name!";

                }
    }
}
