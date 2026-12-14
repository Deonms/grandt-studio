using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private TMP_Text _totalPoints;
    [SerializeField] private MissionManager _points;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _totalPoints = $"Score: {_totalPoints}";   
    }
}
