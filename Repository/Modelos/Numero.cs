namespace Repository.Modelos;

/// <summary>
/// Represents the mapping between an Arabic number and its Roman numeral.
/// Maps to the 'Numero' table in SQLite.
/// </summary>
public class Numero
{
    public int Arabigo { get; set; }
    public string? Romano { get; set; }
}

