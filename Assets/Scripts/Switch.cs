using UnityEngine;
using System.Collections;

public class Switch : MonoBehaviour
{
    Inventory inventory;
    PlayerController _playerController;
    GameManager _gameManager;
    int _puzzleNumber = 3;
    [SerializeField] private Transform _spawnPoint1;
    [SerializeField] private Transform _spawnPoint2;

    void Awake()
    {
        inventory = GameObject.FindGameObjectWithTag("Inventory").GetComponent<Inventory>();
        _gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        _playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
    }

    void Start()
    {
        int spawnIndex = Random.Range(1, 3); // Randomly choose between 1 and 2
        switch (spawnIndex)
        {
            case 1:
                transform.position = _spawnPoint1.position;
                break;
            case 2:
                transform.position = _spawnPoint2.position;
                break;
        }
    }



    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Interact"))
        {
            Debug.Log("Interacting with switch");
            _playerController.OnInteract += PickUpLoot;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        _playerController.OnInteract -= PickUpLoot;
    }

    private void PickUpLoot()
    {
        if (!inventory.hasKey5 || !inventory.hasKey6)
        {
            Debug.Log("Cannot activate switch without both items.");
            return;
        }
        inventory.AddKey(_puzzleNumber);
        _gameManager.FinishPuzzle(_puzzleNumber);
        _gameManager._completedPuzzles++;
        Debug.Log("Switch activated!");
        _playerController.OnInteract -= PickUpLoot;
        AUDIOMANAGER.Instance.PlayAudio("MagicWoosh");
        Destroy(gameObject);
    }

}
