using Microsoft.EntityFrameworkCore;

namespace JobHuntTracker.Context;

public interface IApplicationStore
{
    Task<List<Application>> GetAllAsync();
    Task<Application> AddAsync(Application app);
    Task UpdateAsync(Application app);
    Task DeleteAsync(int id);
}

public class SqliteApplicationStore(JobHuntDb _db) : IApplicationStore
{

    public async Task<List<Application>> GetAllAsync()
    {
        return await _db.Applications.AsNoTracking()
            .OrderByDescending(x => x.Date ?? DateOnly.MinValue)
            .ToListAsync();
    }

    public async Task<Application> AddAsync(Application app)
    {
        app.Id = 0; 
        _db.Applications.Add(app);
        await _db.SaveChangesAsync();
        _db.Entry(app).State = EntityState.Detached;
        return app;
    }

    public async Task UpdateAsync(Application app)
    {
        var local = _db.Applications.Local.FirstOrDefault(e => e.Id == app.Id);
        if (local != null)
            _db.Entry(local).State = EntityState.Detached;

        _db.Attach(app);
        _db.Entry(app).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        _db.Entry(app).State = EntityState.Detached;
    }

    public async Task DeleteAsync(int id)
    {
        var stub = new Application { Id = id };
        _db.Attach(stub);
        _db.Remove(stub);
        await _db.SaveChangesAsync();
    }
}
