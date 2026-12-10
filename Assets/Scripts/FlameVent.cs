using UnityEngine;

public class FlameVent : MonoBehaviour
{
    PlayerController _playerController;
    [SerializeField] ParticleSystem firePTC;
    ParticleSystem fireInstance;
    bool _isActive = false;

    void Awake()
    {
        _playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
    }

    void Start()
    {
        ActivateFlameVent();
    }

    async Awaitable ActivateFlameVent()
    {
        Vector3 spawnPosition = transform.position;
        spawnPosition.z = transform.position.z + 0.1f;

        AUDIOMANAGER.Instance.PlayAudio("Flame");
        _isActive = true;
        ParticleSystem fireInstance = Instantiate(firePTC, spawnPosition, Quaternion.identity);
        // Debug.Log("Flame vent activated.");
        await Awaitable.WaitForSecondsAsync(2.0f); // Duration for which the flame vent is active.
        await DeactivateFlameVent();
    }

    async Awaitable DeactivateFlameVent()
    {
        _isActive = false;
        // Debug.Log("Flame vent deactivated.");
        await Awaitable.WaitForSecondsAsync(5.0f); // Cooldown duration before the flame vent can be activated again.
        await ActivateFlameVent();
        // Add logic to deactivate the flame vent, such as disabling particle effects.
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && _isActive)
        {
            Debug.Log("Player entered the flame vent area.");
            _playerController.Stun(1.5f); // Stun the player for 1 second when they enter the flame vent area.
            // Add logic for what happens when the player enters the flame vent area
        }
    }
}
