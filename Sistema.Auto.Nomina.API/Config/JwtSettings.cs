namespace Sistema.Auto.Nomina.API.Config;

public class JwtSettings
{
    public const string SectionName = "Jwt";

    public const string HardcodedSecretKey = "LAB_SECRET_KEY_DO_NOT_USE_IN_PRODUCTION_123456789";

    public string Issuer { get; set; } = "AutoNomina.API";

    public string Audience { get; set; } = "AutoNomina.Frontend";

    public int ExpirationMinutes { get; set; } = 120;
}
