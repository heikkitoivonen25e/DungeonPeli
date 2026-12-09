using UnityEngine;

public class LootP3 : MonoBehaviour
{
    [SerializeField] private Inventory _inventory;
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private Transform _spawnPoint1;
    [SerializeField] private Transform _spawnPoint2;

    void Awake()
    {
        _playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        _inventory = GameObject.FindGameObjectWithTag("Inventory").GetComponent<Inventory>();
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
        if (_inventory.hasItem1 && _inventory.hasItem2)
        {
            Destroy(gameObject);
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Interact"))
        {
            Debug.Log("Interacting with loot");

            _playerController.OnInteract += PickUpLoot;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        _playerController.OnInteract -= PickUpLoot;
    }

    private void PickUpLoot()
    {
        if (_inventory.hasItem1 == false)
        {
            _inventory.AddKey(5);
            _playerController.OnInteract -= PickUpLoot;
            Debug.Log("Picked up item 1");
            Destroy(gameObject);
            return;
        }
        else if (_inventory.hasItem2 == false)
        {
            _inventory.AddKey(6);
            _playerController.OnInteract -= PickUpLoot;
            Debug.Log("Picked up item 2");
            Destroy(gameObject);
            return;
        }
        else
        {
            Debug.Log("Both items already picked up.");
            _playerController.OnInteract -= PickUpLoot;
            Destroy(gameObject);
            return;
        }
    }
}
