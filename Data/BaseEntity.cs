using System.ComponentModel.DataAnnotations;

namespace HaladoProgBeadando.Data;

public class BaseEntity
{
    [Key] public long Id { get; set; }
}