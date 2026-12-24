using UnityEngine;
using UnityEngine.SceneManagement;

public class ClearSceneTouchPortal : MonoBehaviour
{
    public string gameSceneName = "SampleScene";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(gameSceneName);
        }
    }
}