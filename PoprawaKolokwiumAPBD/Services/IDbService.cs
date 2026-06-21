using PoprawaKolokwiumAPBD.DTOs;

namespace PoprawaKolokwiumAPBD.Services;

public interface IDbService
{
    public Task<GetCharacterDto?> GetCharacterWithTitles(int id, int titlesCount);

    public Task AddToBackpack(int id, List<int> itemIds);
}
