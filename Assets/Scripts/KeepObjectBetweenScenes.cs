using UnityEngine;

public class KeepObjectBetweenScenes : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
}