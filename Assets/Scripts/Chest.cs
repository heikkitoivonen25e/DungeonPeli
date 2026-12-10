using UnityEngine;

public class Chest : MonoBehaviour
{
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private Inventory _inventory;
    [SerializeField] private int _puzzleNumber;

    void Awake()
    {
        _gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        _playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        _inventory = GameObject.FindGameObjectWithTag("Inventory").GetComponent<Inventory>();
    }


    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Interact"))
        {
            // _playerController = collision.GetComponentInParent<PlayerController>();
            Debug.Log("Interacting with chest");

            _playerController.OnInteract += PickUp;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        _playerController.OnInteract -= PickUp;
    }

    public void PickUp()
    {
        AUDIOMANAGER.Instance.PlayAudio("ChestOpen");
       _inventory.AddKey(_puzzleNumber);
        _playerController.OnInteract -= PickUp;
        Destroy(gameObject);
        _gameManager.FinishPuzzle(_puzzleNumber);
    }

}
