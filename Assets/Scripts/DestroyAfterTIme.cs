using System.Threading.Tasks;
using UnityEngine;

public class DestroyAfterTIme : MonoBehaviour
{
    [SerializeField] float _duration;
    async Awaitable OnEnable()
    {
        await Awaitable.WaitForSecondsAsync(_duration);
        Destroy(gameObject);
    }
}
