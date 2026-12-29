return GameLauncher.RunDev<AlvorPong.RootLoadState>(
    new()
    {
        GameName = AlvorPong.AlvorPongLaunchRegistration.GameName,
        EnvPrefix = AlvorPong.AlvorPongLaunchRegistration.EnvPrefix,
        Description = AlvorPong.AlvorPongLaunchRegistration.Description,
        CreateGraphicsHost = static () => new GlfwOpenGLHost(),
        CreateSharedSetups = static (_, _) =>
        [
            new UiSetup(),
            new EngineShortcutsSetup(),
            new PerfOverlaySetup(),
        ],
    },
    args,
    new BridgeSetup());
