using UnityEngine;

public class Plate : MonoBehaviour
{
    [SerializeField] public bool _isPressed = false;
    [SerializeField] private Puzzle2 _puzzle2;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("Enemy"))
        {
            AUDIOMANAGER.Instance.PlayAudio("PressurePlate");
            Debug.Log("Plate pressed");
            _isPressed = true;
            _puzzle2.CheckPuzzleCompletion();
        }
    }

    async Awaitable OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("Enemy"))
        {
            AUDIOMANAGER.Instance.PlayAudio("PressurePlate");
            Debug.Log("Plate released");
            await Awaitable.WaitForSecondsAsync(0.75f); // grace period.
            _isPressed = false;
        }
    }
}
