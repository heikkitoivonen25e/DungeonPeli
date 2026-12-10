using UnityEngine;

public class Threshold : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private int _completedPuzzlesRequired;


    void Awake()
    {
        _gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
    }

    public void CheckThreshold()
    {
        Debug.Log("Checking threshold...");
        if (_gameManager._completedPuzzles >= _completedPuzzlesRequired)
        {
            Debug.Log("Threshold met!");
            Destroy(gameObject);
            AUDIOMANAGER.Instance.PlayAudio("LargeGateOpen");
        }
        else
        {
            Debug.Log("Threshold not met.");
            // Add logic for what happens when the threshold is not met
        }
    }

}
