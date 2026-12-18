var paths = new GameUserPaths("AlvorPong");
RootLoop.Run<AlvorPong.RootLoadState>(
    new GlfwOpenGLHost(),
    new UiSetup(),
    new EngineShortcutsSetup(),
    new PerfOverlaySetup(),
    new WindowConfigSetup(paths.WindowConfigPath),
    new InputConfigSetup(paths.ControlsConfigPath));
