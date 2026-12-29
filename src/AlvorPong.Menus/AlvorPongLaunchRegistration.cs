namespace AlvorPong;

/// <summary>Shared launch metadata and configuration registration for AlvorPong Release and <c>.Dev</c> launchers.</summary>
public static class AlvorPongLaunchRegistration
{
    /// <summary>Canonical game name for <c>Documents/My Games/AlvorPong</c>.</summary>
    public const string GameName = "AlvorPong";

    /// <summary>Environment variable prefix for AlvorPong configuration.</summary>
    public const string EnvPrefix = "ALVORPONG";

    /// <summary>CLI description shown in <c>--help</c>.</summary>
    public const string Description = "Classic Pong game built on AlvorKit.";

    /// <summary>Creates a standalone <see cref="ConfigBuilder"/> for tests and headless harnesses.</summary>
    public static ConfigBuilder CreateBuilder() =>
        new ConfigBuilder()
            .WithDescription(Description)
            .WithEnvPrefix(EnvPrefix)
            .Add<RootLaunchConfig>();
}
