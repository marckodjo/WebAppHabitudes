using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebAppHabitudes.Data;
using WebAppHabitudes.Models;

namespace WebAppHabitudes.Services
{
    public class HabitudeService
    {
        private readonly ApplicationDbContext _context;

        public HabitudeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Habitude>> GetAllAsync()
        {
            return await _context.Habitudes.ToListAsync();
        }

        public async Task<Habitude?> GetByIdAsync(int id)
        {
            return await _context.Habitudes.FindAsync(id);
        }

        public async Task<Habitude> CreateAsync(Habitude habitude)
        {
            _context.Habitudes.Add(habitude);
            await _context.SaveChangesAsync();
            return habitude;
        }

        public async Task<bool> UpdateAsync(Habitude habitude)
        {
            var existing = await _context.Habitudes.FindAsync(habitude.Id);
            if (existing == null)
                return false;

            existing.Nom = habitude.Nom;
            existing.Frequence = habitude.Frequence;
            existing.DerniereSaisie = habitude.DerniereSaisie;
            existing.Notes = habitude.Notes;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var habitude = await _context.Habitudes.FindAsync(id);
            if (habitude == null)
                return false;

            _context.Habitudes.Remove(habitude);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}