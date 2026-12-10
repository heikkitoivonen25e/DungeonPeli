using UnityEngine;

public class Puzzle1 : MonoBehaviour
{
    [SerializeField] private Button _button1;
    [SerializeField] private Button _button2;
    [SerializeField] private Gate _gate;
    [SerializeField] private Chest _chest;
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private PlayerController _playerController;

    void Awake()
    {
        _gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        _playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        if (_gameManager._p1Finished)
        {
            Destroy(_chest.gameObject);
        }
    }

    void OnEnable()
    {
        _gameManager.onReset += ResetPuzzle;
    }

    void OnDisable()
    {
        _gameManager.onReset -= ResetPuzzle;
        
    }

    public void CheckPuzzleCompletion()
    {
        Debug.Log("Checking puzzle completion...");
        if (_button1._isPressed && _button2._isPressed)
        {
            Debug.Log("Puzzle completed!");
            // _gate.gameObject.SetActive(false);
            Destroy(_gate.gameObject);
            AUDIOMANAGER.Instance.PlayAudio("GateOpen");
            _gameManager._completedPuzzles++;
            _playerController.OnInteract -= CheckPuzzleCompletion;
            _gameManager.CheckThresholds();
        }
    }

    void ResetPuzzle()
    {
        // Debug.Log("Resetting puzzle...");
        // _button1.ResetButton();
        // _button2.ResetButton();
        // _gate.gameObject.SetActive(true);
    }


}
