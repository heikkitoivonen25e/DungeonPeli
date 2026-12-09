using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public bool hasKey1 = false;
    public bool hasKey2 = false;
    public bool hasKey3 = false;
    public bool hasKey4 = false;
    public bool hasKey5 = false;
    public bool hasKey6 = false;

    public Image Key1;
    public Image Key2;
    public Image Key3;
    public Image Key4;
    public Image Key5;
    public Image Key6;

    private void Awake()
    {
        Key1.enabled = false;
        Key2.enabled = false;
        Key3.enabled = false;
        Key4.enabled = false;
        Key5.enabled = false;
        Key6.enabled = false;
    }

    public void AddKey(int keyNumber)
    {
        switch (keyNumber)
        {
            case 1:
                hasKey1 = true;
                Key1.enabled = true;
                break;
            case 2:
                // Add logic for key 2
                break;
            case 3:
                // Add logic for key 3
                break;
            case 4:
                // Add logic for key 4
                break;
            case 5:
                hasItem1 = true;
                break;
            case 6:
                hasItem2 = true;
                break;
            default:
                Debug.LogWarning("Invalid key number: " + keyNumber);
                break;
            // Add more cases for additional keys if needed
            case 2:
                hasKey2 = true;
                Key2.enabled = true;
                break;

            case 3:
                hasKey3 = true;
                Key3.enabled = true;
                break;

            case 4:
                hasKey4 = true;
                Key4.enabled = true;
                break;

            case 5:
                hasKey5 = true;
                Key5.enabled = true;
                break;

            case 6:
                hasKey6 = true;
                Key6.enabled = true;
                break;
        }
    }



}
