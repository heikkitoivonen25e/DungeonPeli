using UnityEngine;
using System.Collections.Generic;
public class RoomManager : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    public List<GameObject> _puzzleRooms;
    private List<GameObject> _shuffledRooms;
    private List<GameObject> _spawnedRooms = new List<GameObject>();
    Vector2Int[] _roomPositions = new Vector2Int[]
    {
        new Vector2Int(16, 10),
        new Vector2Int(0, 20),
        // new Vector2Int(0, 1),
        // new Vector2Int(1, 1)
    };

    void OnEnable()
    {
        gameManager.onReset += DestroyRooms;
    }

    void Start()
    {
        // GenerateDungeon();
    }

    

    void GenerateDungeon()
    {
        _shuffledRooms = new List<GameObject>(_puzzleRooms);

        for (int i = 0; i < _shuffledRooms.Count; i++)
        {
            int randomIndex = Random.Range(0, i + 1);

            GameObject temp = _shuffledRooms[i];
            _shuffledRooms[i] = _shuffledRooms[randomIndex];
            _shuffledRooms[randomIndex] = temp;
        }
        for (int i = 0; i < _shuffledRooms.Count; i++)
        {
            Debug.Log("Room assigned: " + _shuffledRooms[i].name);
        }
        SpawnRooms();
    }

    void DestroyRooms()
    {
        Debug.Log("Destroying rooms...");
        foreach (GameObject room in _spawnedRooms)
        {
            if (room != null)
            {
                Destroy(room);
            }
        }
        _spawnedRooms.Clear();
        GenerateDungeon();
    }

    void SpawnRooms()
    {
        for (int i = 0; i < _shuffledRooms.Count; i++)
        {
            GameObject room = Instantiate(
                _shuffledRooms[i],
                new Vector3(
                    _roomPositions[i].x,
                    _roomPositions[i].y,
                    0
                ),
                Quaternion.identity
            );

            room.name = _shuffledRooms[i].name;

            _spawnedRooms.Add(room);
        }
    }

    void OnDisable()
    {
        gameManager.onReset -= DestroyRooms;
    }
}
