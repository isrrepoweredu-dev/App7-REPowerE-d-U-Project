using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Tablet : MonoBehaviour
{
    [Header("Tablet Toggles (4 systems)")]
    public Toggle indoorACToggle;
    public Toggle heatPumpToggle;
    public Toggle solarPanelToggle;
    public Toggle thermostatToggle;

    [Header("Problem Objects (Set Active when all toggles checked)")]
    public GameObject acDustParticles;
    public GameObject heatPumpRustPanel;
    public GameObject heatPumpWallStain;
    public GameObject solarPanelDirt;
    public GameObject ui1;
    public GameObject ui2;
    public GameObject ui3;

    [Header("Normal Objects (Set Inactive when all toggles checked)")]
    public GameObject normalACVisual;
    public GameObject normalHeatPumpVisual;
    public GameObject normalSolarPanelVisual;
    public GameObject normalThermostatVisual;

    [Header("UI Feedback")]
    public GameObject problemsAppearedUI;

    private bool problemsTriggered = false;

    private void Start()
    {
        // Hide problems at start
        SetProblemObjects(false);

        // Optional: make sure normal visuals are ON at start
        SetNormalObjects(true);

        if (problemsAppearedUI != null)
            problemsAppearedUI.SetActive(false);

        // Safety check
        if (indoorACToggle == null || heatPumpToggle == null || solarPanelToggle == null || thermostatToggle == null)
        {
            Debug.LogError("[Tablet] One or more Toggle references are NOT assigned in the Inspector.");
        }
    }

    private void Update()
    {
        if (problemsTriggered) return;

        // If any toggle is missing, stop trying
        if (indoorACToggle == null || heatPumpToggle == null || solarPanelToggle == null || thermostatToggle == null)
            return;

        // THIS will always work, no event wiring required
        if (indoorACToggle.isOn &&
            heatPumpToggle.isOn &&
            solarPanelToggle.isOn &&
            thermostatToggle.isOn)
        {
            TriggerProblems();
        }
    }

    private void TriggerProblems()
    {
        problemsTriggered = true;

        SetProblemObjects(true);
        SetNormalObjects(false);

        if (problemsAppearedUI != null)
            problemsAppearedUI.SetActive(true);

        Debug.Log("[Tablet] All toggles checked! Problems activated.");
    }

    private void SetProblemObjects(bool state)
    {
        if (acDustParticles != null) acDustParticles.SetActive(state);
        if (heatPumpRustPanel != null) heatPumpRustPanel.SetActive(state);
        if (heatPumpWallStain != null) heatPumpWallStain.SetActive(state);
        if (solarPanelDirt != null) solarPanelDirt.SetActive(state);
        if (ui1 != null) ui1.SetActive(state);
        if (ui2 != null) ui2.SetActive(state);
        if (ui3 != null) ui3.SetActive(state);
    }

    private void SetNormalObjects(bool state)
    {
        if (normalACVisual != null) normalACVisual.SetActive(state);
        if (normalHeatPumpVisual != null) normalHeatPumpVisual.SetActive(state);
        if (normalSolarPanelVisual != null) normalSolarPanelVisual.SetActive(state);
        if (normalThermostatVisual != null) normalThermostatVisual.SetActive(state);
    }
}
