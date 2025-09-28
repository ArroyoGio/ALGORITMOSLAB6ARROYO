using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using TMPro;

public class PriorityTaskQueue : MonoBehaviour
{
    [SerializeField] private TMP_Text taskText;

    private List<GameTask> taskQueue = new List<GameTask>();

    void Start()
    {
        InitTasks();
        ShowTasks();
        UpdateUI();
    }

    void InitTasks()
    {
        taskQueue.Add(new GameTask(GameTask.TaskType.Buscar, 3));
        taskQueue.Add(new GameTask(GameTask.TaskType.Recolectar, 2));
        taskQueue.Add(new GameTask(GameTask.TaskType.Derrotar, 1));
        taskQueue.Add(new GameTask(GameTask.TaskType.Hablar, 4));

        taskQueue = taskQueue.OrderBy(t => t.priority).ToList();

        Debug.Log("lista inicial de tareas creada.");
    }

    void ShowTasks()
    {
        Debug.Log("Cola actual de tareas:");
        foreach (var task in taskQueue)
        {
            Debug.Log(task);
        }
    }

    public void CompleteTask()
    {
        if (taskQueue.Count > 0)
        {
            var current = taskQueue[0];
            taskQueue.RemoveAt(0);

            Debug.Log("UY, Completaste la tarea: " + current.type);
            UpdateUI();
        }
        else
        {
            taskText.text = "todas las tareas están completadas";
        }
    }

    void UpdateUI()
    {
        if (taskQueue.Count > 0)
        {
            var current = taskQueue[0];
            taskText.text = "tareita actual: " + current.type + " | " + current.GetMessage();
        }
        else
        {
            taskText.text = "todas las tareas completadas";
        }
    }
}