
using System.ComponentModel.DataAnnotations;

namespace GameTournamentApi.Dtos;

public class GameCreateDto
{
    [Required]
    [MinLength(3)]
    public string Title { get; set; } = string.Empty;

    public DateTime Time { get; set; }

    [Required]
    public int TournamentId { get; set; }
}
