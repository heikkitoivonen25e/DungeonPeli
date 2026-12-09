using UnityEngine;

public class VictoryRoom : MonoBehaviour
{
    [SerializeField] VictoryPortal _portal;
    [SerializeField] Inventory inventory;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (inventory.hasKey1 && inventory.hasKey2 && inventory.hasKey3 && inventory.hasKey4)
            {
                Debug.Log("Portal Active. All keys collected.");
                _portal.Activate();
            }
            else
            {
                Debug.Log("You need to collect all keys to win!");
            }
        }
    }
    
}
