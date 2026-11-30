using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class Creditui : MonoBehaviour
{
    void OnEnable()
    {
 var root=GetComponent<UIDocument>().rootVisualElement;
        Button BackButton = root.Q<Button>("BackButton");
        BackButton.clicked += OnBackClicked;
       
   
    }
    
    void OnBackClicked()
    {
        SceneManager.LoadScene("MainMenu");
    }
    
  
}