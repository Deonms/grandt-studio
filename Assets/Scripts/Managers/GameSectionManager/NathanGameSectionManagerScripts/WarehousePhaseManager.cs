using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// WarehousePhaseManager:
/// 
/// 
/// Runs the sections in the warehouse scene (grabbing, scanning, sorting) one after another without changing the scene.
/// Each phase turns on its own objects and starts its own countdown. When the phase ends, those objects turn off again and the next phase begins. 
/// After the last phase, On All Phases Complete fires (normally: load the delivery scene).
/// 
/// The phases are a list in the Inspector, not hard-coded. 
/// So if the team decides that grabbing and scanning are one phase instead of two, that's changed in the Inspector, not in code.
/// </summary>
public class WarehousePhaseManager : MonoBehaviour
{
    /// <summary>
    /// Phase: 
    /// 
    /// [Serializable] lets Unity show this plain class in the Inspector and save it with the scene. 
    /// It's not a MonoBehaviour: it only holds data.
    /// The fields are public because Unity can only save public fields (or [SerializeField] ones) of a class like this.
    /// </summary>
    [Serializable]
    public class Phase
    {
        // Unity shows the first string field as the title of each list entry, so the list in the Inspector reads "Scanning", "Sorting" instead of "Element 0", "Element 1".
        public string name = "New Phase";

        // Objects that should only be active during this phase:
        // the conveyor spawner for scanning, the shelf checkers for sorting, this phase's timer UI, ...
        // Anything that's needed in every phase (the player, the building) does not go in here.
        public List<GameObject> objectsToEnable = new List<GameObject>();

        // This is optional. Leave empty for a phase without a time limit.
        // Untick "Start On Scene Start" on this countdown: the manager starts it.
        // Hook its On Time Up to this manager's NextPhase().
        public CountdownTimer countdown;

        // If we ever need any extra things to do at the start or end of this phase, changed in the Inspector.
        public UnityEvent onPhaseStart;
        public UnityEvent onPhaseEnd;
    }

    [Header("Phases (run from top to bottom)")]
    [SerializeField] private List<Phase> _phases = new List<Phase>();

    [Header("Settings")]
    // Off: wait until something calls StartPhases(), for example after an intro screen.
    [SerializeField] private bool _startOnSceneStart = true;

    [Header("UI (optional)")]
    // Shows the current phase's name, so the player knows what they should be doing.
    [SerializeField] private TextMeshProUGUI _phaseNameText;

    [Header("Events")]
    // Only use one time after the last phase ends. Normally: SceneFlowControls > LoadDelivery.
    [SerializeField] private UnityEvent _onAllPhasesComplete;

    // -1 means "no phase has started yet"
    private int _currentPhaseIndex = -1;
    private bool _allPhasesComplete;

    public int CurrentPhaseIndex => _currentPhaseIndex;
    public bool AllPhasesComplete => _allPhasesComplete;

    // Other scripts can check which phase is running, for example so the scanner only works during the scanning phase:
    // if (phaseManager.CurrentPhaseName == "Scanning") { ... }
    public string CurrentPhaseName
    {
        get
        {
            if (_currentPhaseIndex < 0 || _allPhasesComplete) return "";
            return _phases[_currentPhaseIndex].name;
        }
    }

    private void Awake()
    {
        // Turn off every phase's objects in Awake, so it happens before any of their Start() methods run.
        // Otherwise, for example, the sorting countdown could start ticking while the player is still scanning.
        foreach (Phase phase in _phases)
        {
            SetPhaseObjectsActive(phase, false);
        }
    }

    private void Start()
    {
        if (_startOnSceneStart)
        {
            StartPhases();
        }
    }

    // Starts the first phase. Does nothing if the phases have already started.
    public void StartPhases()
    {
        if (_currentPhaseIndex != -1) return;

        if (_phases.Count == 0)
        {
            Debug.LogWarning("[WarehousePhaseManager] No phases in the list.");
            return;
        }

        BeginPhase(0);
    }

    // Ends the current phase and starts the next one.
    // Called by a countdown's On Time Up, or by a teammate's script when the player finishes a phase early (for example: every package is sorted).
    public void NextPhase()
    {
        // Ignore it before the first phase and after the last one, so a late or double call can't skip anything.
        if (_currentPhaseIndex < 0 || _allPhasesComplete) return;

        EndPhase(_phases[_currentPhaseIndex]);

        int nextIndex = _currentPhaseIndex + 1;

        if (nextIndex >= _phases.Count)
        {
            _allPhasesComplete = true;
            if (_phaseNameText != null) _phaseNameText.text = "";
            Debug.Log("[WarehousePhaseManager] All phases complete");
            _onAllPhasesComplete.Invoke();
            return;
        }

        BeginPhase(nextIndex);
    }

    private void BeginPhase(int index)
    {
        _currentPhaseIndex = index;
        Phase phase = _phases[index];

        SetPhaseObjectsActive(phase, true);

        // Turn the objects on before starting the countdown: a countdown on an inactive object doesn't run its Update, so it would never tick.
        if (phase.countdown != null)
        {
            phase.countdown.StartCountdown();
        }

        if (_phaseNameText != null) _phaseNameText.text = phase.name;

        Debug.Log($"[WarehousePhaseManager] Phase started: {phase.name}");
        phase.onPhaseStart.Invoke();
    }

    private void EndPhase(Phase phase)
    {
        // StopCountdown does NOT fire On Time Up, so ending a phase early can't accidentally make it skip a second phase.
        if (phase.countdown != null)
        {
            phase.countdown.StopCountdown();
        }

        // On Phase End fires before the objects turn off, so whatever listens can still read their state (for example, counting the packages that were scanned).
        phase.onPhaseEnd.Invoke();

        SetPhaseObjectsActive(phase, false);
    }

    private void SetPhaseObjectsActive(Phase phase, bool active)
    {
        foreach (GameObject obj in phase.objectsToEnable)
        {
            // Skip empty slots in the list instead of throwing an error
            if (obj != null)
            {
                obj.SetActive(active);
            }
        }
    }
}
