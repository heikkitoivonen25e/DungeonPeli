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
            default:
                Debug.LogWarning("Unknown puzzle number: " + puzzleNumber);
                break;
        }
    }

    public void CheckThresholds()
    {
        Debug.Log("Checking thresholds...");
        _threshold1.CheckThreshold();
        _threshold2.CheckThreshold();
    }
}
