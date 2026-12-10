using UnityEngine;

public class Puzzle2 : MonoBehaviour
{
    [SerializeField] private Plate _plate1;
    [SerializeField] private Gate _gate;
    [SerializeField] private Plate _plate2;
    [SerializeField] private Chest _chest;
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private PlayerController _playerController;

    void Awake()
    {
        _gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        _playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        if (_gameManager._p2Finished)
        {
            Destroy(_chest.gameObject);
        }
    }

    public void CheckPuzzleCompletion()
    {
        Debug.Log("Checking puzzle completion...");
        if (_plate1._isPressed && _plate2._isPressed)
        {
            Debug.Log("Puzzle completed!");
            Destroy(_gate.gameObject);
            AUDIOMANAGER.Instance.PlayAudio("GateOpen");
            _gameManager._completedPuzzles++;
            _playerController.OnInteract -= CheckPuzzleCompletion;
            _gameManager.CheckThresholds();
        }
    }


}
