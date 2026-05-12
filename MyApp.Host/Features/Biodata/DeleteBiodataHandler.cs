using Microsoft.EntityFrameworkCore;
using MyApp.Host.Data;
using System.Security.Claims;

namespace MyApp.Host.Features.Biodata;

public class DeleteBiodataHandler
{
    private readonly MyAppDbContext _db;

    public DeleteBiodataHandler(MyAppDbContext db)
    {
        _db = db;
    }

    public async Task<bool> Handle(
        int id,
        int userId,
        bool isAdmin)
    {
        var biodata = isAdmin
            ? await _db.Biodatas
                .FirstOrDefaultAsync(x => x.Id == id)

            : await _db.Biodatas
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.UserId == userId);

        if (biodata == null)
            return false;

        _db.Biodatas.Remove(biodata);

        await _db.SaveChangesAsync();

        return true;
    }
}