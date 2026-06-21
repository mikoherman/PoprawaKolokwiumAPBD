using System.ComponentModel.DataAnnotations;

namespace PoprawaKolokwiumAPBD.Entities;

public class Title
{
    [Key]
    public int TitleId { get; set; }
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<CharacterTitle> CharacterTitles { get; set; } = [];
}
