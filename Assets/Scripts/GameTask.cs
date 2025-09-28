using UnityEngine;

public class GameTask
{
    public enum TaskType
    {
        Buscar,
        Recolectar,
        Derrotar,
        Hablar
    }

    public TaskType type;
    public int priority;

    public GameTask(TaskType type, int priority)
    {
        this.type = type;
        this.priority = priority;
    }

    public string GetMessage()
    {
        switch (type)
        {
            case TaskType.Buscar:
                return "busca un objeto perdido en el mapa.";
            case TaskType.Recolectar:
                return "recolecta recursos para continuar.";
            case TaskType.Derrotar:
                return "derrota a los enemigos que hay en el camino.";
            case TaskType.Hablar:
                return "habla con el NPC.";
            default:
                return "tarea desconocida.";
        }
    }

    public override string ToString()
    {
        return $"{type} Prioridad: {priority}";
    }
}
