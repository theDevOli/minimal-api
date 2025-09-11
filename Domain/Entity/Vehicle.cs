
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MinimalApi.Domain.Entity;

public class Vehicle
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }
    [Required]
    [StringLength(150)]
    public string Name { get; set; } = default!;
    [Required]
    [StringLength(100)]
    public string Brand { get; set; } = default!;
    [Required]
    public int Year { get; set; }
}
