using UnityEngine;

public class Statue : MonoBehaviour
{
    [SerializeField] private int _correctPosition;
    [SerializeField] private int _currentPosition;
    Puzzle4 _puzzle4;
    PlayerController _playerController;
    public bool isInCorrectPosition = false;

    void Awake()
    {
        _playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        _puzzle4 = GetComponentInParent<Puzzle4>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Interacting with statue");
            _playerController.OnInteract += RotateStatue;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            _playerController.OnInteract -= RotateStatue;
        }
    }

    void RotateStatue()
    {
        AUDIOMANAGER.Instance.PlayAudio("StatueTurn");
        _currentPosition = (_currentPosition + 1) % 4; // Assuming 4 possible positions (0, 1, 2, 3)
        isInCorrectPosition = (_currentPosition == _correctPosition);
        transform.rotation = Quaternion.Euler(0, 0, _currentPosition * 90); // Rotate the statue visually
        Debug.Log($"Statue rotated to position {_currentPosition}. Correct position: {isInCorrectPosition}");
        _puzzle4.CheckCompletion();
    }
}
