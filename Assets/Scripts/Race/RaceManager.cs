using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class RaceManager : MonoBehaviour
{
    private List<TrackPosition> racers = new List<TrackPosition>();
    public List<TrackPosition> sortedRacers { get; private set; } = new List<TrackPosition>();

    public int PlayerPosition { get; private set; } = 0;

    public TextMeshProUGUI positionText;
    public TextMeshProUGUI lapText;

    public int totalLaps = 3;

    private TrackPosition player;

    void Start()
    {
        StartCoroutine(InitializeRacers());
    }

    private IEnumerator InitializeRacers()
    {
        yield return null; // Wait one frame to ensure everyone has spawned
        racers = FindObjectsByType<TrackPosition>(FindObjectsSortMode.None).ToList();
        player = racers.Find(r => r.isPlayer);
    }

    void Update()
    {
        if (racers.Count == 0 || player == null) return;

        sortedRacers = racers
            .OrderByDescending(tp => tp.CurrentLap)
            .ThenByDescending(tp => tp.WaypointsPassed)
            .ThenBy(tp => tp.GetDistanceToNextWaypoint())
            .ToList();

        PlayerPosition = sortedRacers.IndexOf(player) + 1;
        UpdateUI();
    }

    public void UpdateUI()
    {
        positionText.text = $"Position: {PlayerPosition}{GetSuffix(PlayerPosition)} PLACE";
        lapText.text = $"Lap: {player.CurrentLap}/{totalLaps}";
    }

    private string GetSuffix(int number)
    {
        if (number % 100 is >= 11 and <= 13) return "th";
        return (number % 10) switch
        {
            1 => "st",
            2 => "nd",
            3 => "rd",
            _ => "th"
        };
    }
}
