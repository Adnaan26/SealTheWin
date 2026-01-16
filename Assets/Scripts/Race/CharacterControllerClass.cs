using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterControllerClass : MonoBehaviour
{
    public float speed = 10f;
    public float turnSpeed = 50f;

    public bool LapCompleted = false;
    public int totalLaps = 3;
    private int lapCount = 1;

    private float horizontalInput;
    private float verticalInput;

    private bool raceFinished = false;

    private SFXManager sfxManager; // new 
    public TrackPosition trackPosition;

    [SerializeField] private TextMeshProUGUI lapText;
    [SerializeField] private GameObject WinScreen;

    private WaypointManager waypointManager;

    // Branching path support
    private bool useBranchingPath = false;
    private Waypoint startingWaypoint;
    private Waypoint currentWaypoint;
    private bool hasStartedLap = false;

    void Start()
    {
        sfxManager = FindFirstObjectByType<SFXManager>();// new code 
        
        lapText.text = $"Lap: {lapCount}/{totalLaps}";
        WinScreen.SetActive(false);
        waypointManager = WaypointManager.Instance;

        string sceneName = SceneManager.GetActiveScene().name;
        useBranchingPath = sceneName == "AdvancedRace";

        if (useBranchingPath)
        {
            var graph = FindFirstObjectByType<WaypointGraph>();
            if (graph != null && graph.allWaypoints.Length > 0)
            {
                startingWaypoint = graph.allWaypoints[0];
                currentWaypoint = startingWaypoint;
            }
        }
    }

    void FixedUpdate()
    {
        if (raceFinished)
        {
            Time.timeScale = 0;
            WinScreen.SetActive(true);
            return;
        }

        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        transform.Translate(Vector3.forward * verticalInput * speed * Time.deltaTime);
        transform.Rotate(Vector3.up, horizontalInput * turnSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (raceFinished) return;

        if (useBranchingPath)
        {
            Waypoint enteredWaypoint = other.GetComponent<Waypoint>();
            if (enteredWaypoint == null) return;

            if (!hasStartedLap && enteredWaypoint == startingWaypoint)
            {
                hasStartedLap = true;
                Debug.Log("[Lap] Started first lap.");
                return;
            }

            // If it's a valid connected waypoint
            if (currentWaypoint != null && currentWaypoint.connectedWaypoints.Contains(enteredWaypoint))
            {
                Debug.Log($"[Waypoint] Valid move: {currentWaypoint.name} → {enteredWaypoint.name}");

                currentWaypoint = enteredWaypoint;
                trackPosition?.OnWaypointPassed();

                if (enteredWaypoint == startingWaypoint)
                {
                    lapCount++;
                    lapText.text = $"Lap: {lapCount}/{totalLaps}";
                    trackPosition?.OnLapCompleted();

                    if (lapCount > totalLaps)
                    {
                        raceFinished = true;
                        sfxManager?.PlaySFX("RaceWon");
                        WinScreen.SetActive(true);
                        Time.timeScale = 0;
                    }
                    else
                    {
                        sfxManager?.PlaySFX("lapCompleted");
                    }
                }
                else
                {
                    sfxManager?.PlaySFX("checkpointReached");
                }
            }
        }
        else
        {
            // Linear logic (non-branching track)
            Transform currentWaypointLinear = waypointManager.waypoints[trackPosition.currentWaypointIndex];

            if (other.transform == currentWaypointLinear)
            {
                trackPosition.OnWaypointPassed();
                trackPosition.currentWaypointIndex++;

                if (trackPosition.currentWaypointIndex >= waypointManager.waypoints.Length)
                {
                    LapCompleted = true;
                    lapCount++;
                    lapText.text = $"Lap: {lapCount}/{totalLaps}";
                    trackPosition.OnLapCompleted();
                    trackPosition.currentWaypointIndex = 0;

                    if (lapCount > totalLaps)
                    {
                        raceFinished = true;
                        sfxManager?.PlaySFX("RaceWon");
                        WinScreen.SetActive(true);
                        Time.timeScale = 0;
                    }
                    else
                    {
                        sfxManager?.PlaySFX("lapCompleted");
                    }

                    LapCompleted = false;
                }
                else
                {
                    sfxManager?.PlaySFX("checkpointReached");
                }
            }
        }
    }
}