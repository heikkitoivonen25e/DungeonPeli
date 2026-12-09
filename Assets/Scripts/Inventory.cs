using UnityEngine;

public class Inventory : MonoBehaviour
{
    public bool hasKey1 = false;

    public void AddKey(int keyNumber)
    {
        switch (keyNumber)
        {
            case 1:
                hasKey1 = true;
                break;
            // Add more cases for additional keys if needed
        }
    }



}
