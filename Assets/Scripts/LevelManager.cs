using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class LevelManager : MonoBehaviour
{
    public bool TryRestart()
    {
        return TryLoad(SceneManager.GetActiveScene().buildIndex);
    }

    public bool TryOpenNext()
    {
        int current = SceneManager.GetActiveScene().buildIndex;
        int count = SceneManager.sceneCountInBuildSettings;
        if (current < 0 || count == 0)
            return TryLoad(-1);

        return TryLoad((current + 1) % count);
    }

    private bool TryLoad(int index)
    {
        if (index < 0 || index >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError("Add the active AirSurfer level to Build Settings before navigating levels.", this);
            return false;
        }

        SceneManager.LoadScene(index);
        return true;
    }
}
