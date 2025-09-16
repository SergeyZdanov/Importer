namespace Importer.Core.Entities;

public class Candle
{
    /// <summary>
    /// Первичный ключ
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// Символ финансового инструмента
    /// </summary>
    public required string Symbol { get; set; }

    /// <summary>
    /// Название биржи, откуда получены данные
    /// </summary>
    public required string Exchange { get; set; }

    /// <summary>
    /// Временная метка начала периода свечи (в UTC).
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Цена открытия за период.
    /// </summary>
    public decimal Open { get; set; }

    /// <summary>
    /// Максимальная цена за период.
    /// </summary>
    public decimal High { get; set; }

    /// <summary>
    /// Минимальная цена за период.
    /// </summary>
    public decimal Low { get; set; }

    /// <summary>
    /// Цена закрытия за период.
    /// </summary>
    public decimal Close { get; set; }
}