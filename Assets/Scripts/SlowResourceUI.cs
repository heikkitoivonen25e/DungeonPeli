using TMPro;
using UnityEngine;

public class SlowResourceUI : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private TMP_Text resourceText;

    private void Update()
    {
        resourceText.text =
            $"x{player.SlowResource:0}";
    }
}