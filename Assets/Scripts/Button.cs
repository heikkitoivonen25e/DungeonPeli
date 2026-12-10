using UnityEngine;

public class Button : MonoBehaviour
{
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private Puzzle1 _puzzle1;
    public bool _isPressed = false;

    void Awake()
    {
        _playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        _puzzle1 = GetComponentInParent<Puzzle1>();
    }

    public void ResetButton()
    {
        Debug.Log("Resetting button...");
        _isPressed = false;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Interact") && !_isPressed)
        {
            // _playerController = collision.GetComponentInParent<PlayerController>();
            Debug.Log("Interacting");

            _playerController.OnInteract += PressButton;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        _playerController.OnInteract -= PressButton;
    }
    private void PressButton()
    {
        AUDIOMANAGER.Instance.PlayAudio("ButtonPress");
        _isPressed = true;
        _playerController.OnInteract -= PressButton;
        _puzzle1.CheckPuzzleCompletion();
    }
}
