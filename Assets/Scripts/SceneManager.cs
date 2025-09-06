using UnityEngine;
using UnityEngine.SceneManagement; // needed for scene loading

public class MySceneManager : MonoBehaviour
{
    // Example: load Tutorial scene
    public void LoadTutorial()
    {
        SceneManager.LoadScene("Tutorial"); 
        // OR use index if you prefer: SceneManager.LoadScene(1);
    }

    // Optional: quit the game
    public void QuitGame()
    {
        Debug.Log("Quit pressed");
        Application.Quit();
    }
}
