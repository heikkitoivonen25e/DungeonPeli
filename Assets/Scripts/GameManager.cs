using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    private int _lives = 3; // tarvitaanko?
    
    [SerializeField] private GameObject _player;
    [Header("Resetoitavat asiat")]
    [SerializeField] private GameObject[] _resettableObjects;
    public Threshold _threshold1;
    public Threshold _threshold2;
    private GameManager Instance;
    public Action onReset;

    public int _completedPuzzles = 0;
    [SerializeField] public bool _p1Finished = false;
    [SerializeField] public bool _p2Finished = false;
    [SerializeField] public bool _p3Finished = false;
    [SerializeField] public bool _p4Finished = false;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        ResetMap();
    }

    public void ResetMap()
    {
        Debug.Log("Resetting map...");
        _completedPuzzles = 0;
        // koodi myöhemmin.
        // 
        onReset?.Invoke();
        AUDIOMANAGER.Instance.PlayAudio("MapReset");
        AUDIOMANAGER.Instance.PlayAudio("PlayerDeath");
        AUDIOMANAGER.Instance.PlayAudio("EnemyAttack");
    }

    public void FinishPuzzle(int puzzleNumber)
    {
        Debug.Log("Puzzle " + puzzleNumber + " completed!");
        switch (puzzleNumber)
        {
            case 1:
                _p1Finished = true;
                break;
            case 2:
                _p2Finished = true;
                break;
            case 3:
                _p3Finished = true;
                break;
            case 4:
                _p4Finished = true;
                break;
            default:
                Debug.LogWarning("Unknown puzzle number: " + puzzleNumber);
                break;
        }
    }

    public void CheckThresholds()
    {
        Debug.Log("Checking thresholds...");
        if ( _threshold1 != null)
        {
            _threshold1.CheckThreshold();
        }
        if (_threshold2 != null)
        {
            _threshold2.CheckThreshold();
        }
    }
}
