namespace Lesson05;

internal class TaskItem
{
    /// <summary>
    /// Уникальный идентификатор
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название задачи
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// Статус выполнения
    /// </summary>
    public bool IsCompleted  { get; set; }

    public TaskItem(int id, string title) 
    {
        Id = id;
        Title = title;
    }

    /// <summary>
    /// Метод для отметки ее выполнения
    /// </summary>
    /// <returns></returns>
    public bool TryComplete()
    {
        if (IsCompleted )
        {
            return false;
        }

        IsCompleted  = true;
        return true;
    }

    /// <summary>
    /// Выполненую задачу вернуть в работу
    /// </summary>
    /// <returns></returns>
    public bool TryReopen() 
    {
        if (!IsCompleted )
        {
            return false;
        }

        IsCompleted  = false;
        return true;
    }

    /// <summary>
    /// Изменить имя задачи
    /// </summary>
    /// <param name="newTitle"></param>
    /// <returns></returns>
    public bool TryRename(string? newTitle)
    {
        if(String.IsNullOrWhiteSpace(newTitle))
        {
            return false;
        }

        Title = newTitle;

        return true;
    }

    public string GetStatus()
    {
        return IsCompleted  ? "Выполнена" : "В работе";
    }


}
