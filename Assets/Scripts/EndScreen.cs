using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreen : MonoBehaviour
{
    public void Return()
    {
        SceneManager.LoadScene(0);
    }
}
