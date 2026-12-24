using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
public class DailyTasksUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject tasksPanel;
    public TMP_Text tasksText;
    [Header("Settings")]
    public bool showOnStart = true;
    private void Start()
    {
        if (tasksPanel != null)
            tasksPanel.SetActive(showOnStart);
        UpdateTasks();
    }
    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.hKey.wasPressedThisFrame)
        {
            ToggleTasks();
        }
    }
    private void ToggleTasks()
    {
        if (tasksPanel == null) return;
        tasksPanel.SetActive(!tasksPanel.activeSelf);
    }
    private void UpdateTasks()
    {
        if (tasksText == null) return;
        tasksText.text =
            "DAILY TASKS:\n\n" +
            "□ Clean the house\n\n" +
            "□ Eat your food\n\n" +
            "□ Check the cameras every night before you sleep";
    }
}