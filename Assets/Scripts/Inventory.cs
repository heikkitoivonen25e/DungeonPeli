using UnityEngine;

public class Inventory : MonoBehaviour
{
    public bool hasKey1 = false;
    public bool hasKey2 = false;
    public bool hasKey3 = false;
    public bool hasKey4 = false;
    public bool hasItem1 = false;
    public bool hasItem2 = false;

    public void AddKey(int keyNumber)
    {
        switch (keyNumber)
        {
            case 1:
                hasKey1 = true;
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
        }
    }



}
