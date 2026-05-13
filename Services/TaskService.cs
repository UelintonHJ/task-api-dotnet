using Microsoft.EntityFrameworkCore;

public class TaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskItem>> GetAll()
    {
        return await _context.Tasks
        .AsNoTracking()
        .ToListAsync();
    }

    public async Task<TaskItem> Create(TaskCreateDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            IsCompleted = false
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        return task;
    }

    public async Task<TaskItem?> Update(int id, TaskUpdateDto updateTask)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) return null;

        task.Title = updateTask.Title;
        task.IsCompleted = updateTask.IsCompleted;

        if (updateTask.IsCompleted)
        {
            task.Status = TaskStatus.Done;
        }
        else
        {
            task.Status = TaskStatus.InProgress;
        }
    
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<bool> Delete(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) return false;

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<TaskItem?> GetById(int id)
    {
        return await _context.Tasks
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);
    }
}