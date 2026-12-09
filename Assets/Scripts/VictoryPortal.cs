using UnityEngine;

public class VictoryPortal : MonoBehaviour
{
    [SerializeField] Rigidbody2D _victoryRoom;
    bool _active = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
           Win();
        }
    }

    void Win()
    {
        if (_active)
        {
            Debug.Log("You win!");
            // voitto screen hud.
        }
        else
        {
            Debug.Log("Issue, portal inactive");
        }
        
    }

    public void Activate()
    {
        _active = true;
        // visuaaliset kamat.
    }
}
