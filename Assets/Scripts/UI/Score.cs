using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private TMP_Text _totalPoints;
    [SerializeField] private MissionManager _points;
    [SerializeField] private double _totalPointsValue;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _totalPointsValue = _points.currentScore;
        //_totalPointsValue = ;
        _totalPoints.text = $"Score: {_totalPointsValue}";   
    }
}
