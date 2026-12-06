
using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    public static bool openLevelSelectionOnLoad = false;

    public GameObject levelSelectionPanel;

    private void Start()
    {
        if (openLevelSelectionOnLoad)
        {
            levelSelectionPanel.SetActive(true);
            openLevelSelectionOnLoad = false;
        }
    }
}
