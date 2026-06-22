public interface IIdentifier
{
    /// <summary>
    /// Prefixo da entidade. Ex.: USR, PRO, PED.
    /// </summary>
    string Prefix { get; }

    /// <summary>
    /// Código alfanumérico em Base 36.
    /// </summary>
    string Code { get; }

    /// <summary>
    /// Código de verificação do identificador.
    /// </summary>
    string CheckDigit { get; }

    /// <summary>
    /// Identificador completo.
    /// Ex.: USR-1A2B3C4D5E6F7G8H-9K
    /// </summary>
    string Value { get; }
}