using UnityEngine;
using UnityEngine.SceneManagement;

public class ClearSceneButton : MonoBehaviour
{
    [Tooltip("Exact scene name in File > Build Settings")]
    public string gameSceneName = "SampleScene";

    // Hook this up to your UI Button's OnClick() event
    public void BackToGameScene()
    {
        SceneManager.LoadScene(gameSceneName);
    }
}