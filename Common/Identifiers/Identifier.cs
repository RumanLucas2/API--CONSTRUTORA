using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

public sealed class Identifier : IIdentifier, IEquatable<Identifier>
{
    private static readonly Regex PrefixRegex =
        new("^[A-Z0-9]{1,3}$", RegexOptions.Compiled);

    private static readonly Regex CodeRegex =
        new("^[0-9A-Z]{16}$", RegexOptions.Compiled);

    private static readonly Regex CheckDigitRegex =
        new("^[0-9A-Z]{2}$", RegexOptions.Compiled);

    /// <summary>
    /// Prefixo do identificador.
    /// Ex.: USR, PRO, PED, ADM.
    /// </summary>
    [MaxLength(3)]
    public string Prefix { get; }

    /// <summary>
    /// Código alfanumérico Base 36, com 16 caracteres.
    /// </summary>
    [MaxLength(16)]
    public string Code { get; }

    /// <summary>
    /// Código verificador com 2 caracteres Base 36.
    /// </summary>
    [MaxLength(2)]
    public string CheckDigit { get; }

    /// <summary>
    /// Ex.: USR-1A2B3C4D5E6F7G8H-9K
    /// </summary>
    public string Value => $"{Prefix}-{Code}-{CheckDigit}";

    public Identifier(string prefix, string code, string checkDigit)
    {
        Prefix = NormalizePrefix(prefix);
        Code = NormalizeCode(code);
        CheckDigit = NormalizeCheckDigit(checkDigit);
    }

    public override string ToString()
    {
        return Value;
    }

    public bool Equals(Identifier? other)
    {
        if (other is null)
            return false;

        return Prefix == other.Prefix
            && Code == other.Code
            && CheckDigit == other.CheckDigit;
    }

    public override bool Equals(object? obj)
    {
        return obj is Identifier other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Prefix, Code, CheckDigit);
    }

    private static string NormalizePrefix(string prefix)
    {
        if (string.IsNullOrWhiteSpace(prefix))
            throw new ArgumentException("O prefixo é obrigatório.", nameof(prefix));

        prefix = prefix.Trim().ToUpperInvariant();

        if (!PrefixRegex.IsMatch(prefix))
        {
            throw new ArgumentException(
                "O prefixo deve ter de 1 a 3 caracteres alfanuméricos.",
                nameof(prefix));
        }

        return prefix;
    }

    private static string NormalizeCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("O código é obrigatório.", nameof(code));

        code = code.Trim().ToUpperInvariant();

        if (!CodeRegex.IsMatch(code))
        {
            throw new ArgumentException(
                "O código deve possuir exatamente 16 caracteres Base 36.",
                nameof(code));
        }

        return code;
    }

    private static string NormalizeCheckDigit(string checkDigit)
    {
        if (string.IsNullOrWhiteSpace(checkDigit))
            throw new ArgumentException(
                "O dígito verificador é obrigatório.",
                nameof(checkDigit));

        checkDigit = checkDigit.Trim().ToUpperInvariant();

        if (!CheckDigitRegex.IsMatch(checkDigit))
        {
            throw new ArgumentException(
                "O dígito verificador deve possuir exatamente 2 caracteres Base 36.",
                nameof(checkDigit));
        }

        return checkDigit;
    }
}