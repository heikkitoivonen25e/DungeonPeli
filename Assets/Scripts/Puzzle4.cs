using UnityEngine;

public class Puzzle4 : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [Header("Statues")]
    [SerializeField] private Statue _statue1;
    [SerializeField] private Statue _statue2;
    [SerializeField] private Statue _statue3;
    [SerializeField] private Statue _statue4;
    [Header("Gates")]
    [SerializeField] private GameObject _gateCluster;
    [Header("Chest")]
    [SerializeField] private GameObject _chest;

    void Awake()
    {
        _gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        if (_gameManager._p4Finished)
        {
            Destroy(_chest);
        }
    }

    public void CheckCompletion()
    {
        if (_statue1.isInCorrectPosition && _statue2.isInCorrectPosition && _statue3.isInCorrectPosition && _statue4.isInCorrectPosition)
        {
            Debug.Log("Puzzle 4 completed!");
            Destroy(_gateCluster);
            AUDIOMANAGER.Instance.PlayAudio("GateOpen");
            _gameManager._completedPuzzles++;
            _gameManager.CheckThresholds();
        }
    }
}
