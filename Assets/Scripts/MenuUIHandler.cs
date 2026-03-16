using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class MenuUIHandler : MonoBehaviour
{
    public TMP_InputField playerInputField;
    public TMP_Text placeholderText;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        placeholderText.text = "Put a name here";
    }
    public void StartNew()
    {
        InputName();

        if (playerInputField.text != "") 
        {
            SceneManager.LoadScene(1);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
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
