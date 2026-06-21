using Microsoft.EntityFrameworkCore;
using PoprawaKolokwiumAPBD.Data;
using PoprawaKolokwiumAPBD.DTOs;
using PoprawaKolokwiumAPBD.Entities;
using PoprawaKolokwiumAPBD.Exceptions;

namespace PoprawaKolokwiumAPBD.Services;

public class DbService : IDbService
{
    private readonly AppDbContext _context;

    public DbService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<GetCharacterDto?> GetCharacterWithTitles(int id, int titlesCount)
    {
        var character = await _context.Characters.FirstOrDefaultAsync(ch => ch.CharacterId == id);

        if (character == null)
        {
            return null;
        }

        var result = await _context.Characters
            .Where(ch => ch.CharacterId == id)
            .Select(ch => new GetCharacterDto
            {
                FirstName = ch.FirstName,
                LastName = ch.LastName,
                CurrentWeight = ch.CurrentWeight,
                MaxWeight = ch.MaxWeight,
                BackpackItems = ch.Backpacks
            .Select(bp => new BackpackItemDto
            {
                ItemName = bp.Item.Name,
                ItemWeight = bp.Item.Weight,
                Amount = bp.Amount
            }).ToList(),
                Titles = ch.CharacterTitles
                .OrderByDescending(ct => ct.AcquiredAt)
                .Take(titlesCount)
                .Select(ct => new TitleDto
                {
                    Title = ct.Title.Name,
                    AcquiredAt = ct.AcquiredAt
                }).ToList()
            }).FirstOrDefaultAsync();

        return result;
    }

    public async Task AddToBackpack(int id, List<int> itemIds)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var character = await _context.Characters.FirstOrDefaultAsync(ch => ch.CharacterId == id);
            if (character is null)
                throw new NotFoundException("Character not found.");

            int sumWeight = 0;
            foreach (int itemId in itemIds)
            {
                var item = await _context.Items.FirstOrDefaultAsync(i => i.ItemId == itemId);
                if (item is null)
                    throw new NotFoundException("Item not found.");
                sumWeight += item.Weight;
            }

            if (character.CurrentWeight + sumWeight > character.MaxWeight)
                throw new ConflictException("Character cannot carry that much weight.");

            character.CurrentWeight = character.CurrentWeight + sumWeight;

            await _context.Backpacks.AddRangeAsync(itemIds.Select(itemId => new Backpack()
            {
                CharacterId = id,
                ItemId = itemId,
                Amount = 1
            }));

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}

public interface IDbService
{
    public Task<GetCharacterDto?> GetCharacterWithTitles(int id, int titlesCount);

    public Task AddToBackpack(int id, List<int> itemIds);
}
