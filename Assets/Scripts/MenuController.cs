using UnityEngine;
using UnityEngine.SceneManagement; 

public class MenuController : MonoBehaviour
{
    public void OpenInstruction()
    {
        SceneManager.LoadScene("InstructionScene"); 
    }
    public void PlayGame()
    {
        SceneManager.LoadScene("SampleScene"); 
    }
    public void ExitGame()
    {
        Application.Quit();
    }
    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}