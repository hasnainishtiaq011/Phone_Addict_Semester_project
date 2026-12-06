using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectionManager : MonoBehaviour
{
    public void OpenLevel1()
    {
        SceneManager.LoadScene("Level1_Home");
    }
}