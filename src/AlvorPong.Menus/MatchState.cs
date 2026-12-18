namespace AlvorPong;

/// <summary>Runs one Pong match: action input, simulation steps, scoring, pause, and state transitions.</summary>
[Match]
public class MatchState(
    RootBackbuffer backbuffer,
    RootState state,
    RootUi ui,
    AppControls controls,
    AppPauseMenu pauseMenu,
    AppBlendUi bl,
    MatchScope scope,
    MatchConfig config,
    MatchInput input,
    MatchSimulation simulation,
    MatchEntLifetime ents,
    MatchScore score,
    MatchRenderer renderer,
    MatchAudio audio,
    MatchCursor cursor) : State
{
    private EntMut pauseNode;
    private InputContextLease matchLease;
    private InputContextLease pauseMenuLease;
    private bool paused;
    private bool continuingToMatchOver;

    public override void Load()
    {
        matchLease = controls.MatchContext.Acquire();
        audio.StartServe();
    }

    public override void Unload()
    {
        HidePauseMenu(false);
        matchLease.Dispose();
        cursor.Show();

        if (!continuingToMatchOver)
            ents.Unload();
    }

    public override void Update(double delta)
    {
        if (paused)
        {
            if (controls.Back.WasPressed || ui.Input.Cancel.WasPressed)
                HidePauseMenu(true);

            cursor.Update(delta, paused);
            input.Clear();
            return;
        }

        if (controls.Pause.WasPressed)
        {
            ShowPauseMenu();
            cursor.Update(delta, paused);
            input.Clear();
            return;
        }

        cursor.Update(delta, paused);
        input.Set(controls.LeftPaddle.Value, controls.RightPaddle.Value);
        var scorer = simulation.Step(delta, out var events);
        audio.Update(events);

        if (scorer is not { } side)
            return;

        audio.PointScored();
        score.Add(side);

        if (score.Winner != null)
        {
            audio.MatchOver();
            continuingToMatchOver = true;
            state.Current = scope.New<MatchOverState>();
            return;
        }

        simulation.Reset(towards: side == MatchSide.Left ? MatchSide.Right : MatchSide.Left);
        audio.StartServe();
    }

    public override void Draw() => renderer.Draw();

    public override void Render() => backbuffer.Clear(bl.S.Palette.AppBackground);

    private void ShowPauseMenu()
    {
        audio.PauseIn();
        paused = true;
        matchLease.Dispose();
        pauseMenuLease = controls.MenuContext.Acquire();
        pauseNode = Node(ui.Default.Root)
            .SizeRelativeV((1, 1));
        {
            pauseMenu.Create(pauseNode, new AppPauseView(config, score, () => HidePauseMenu(true)));
        }
    }

    private void HidePauseMenu(bool playSound)
    {
        if (!paused)
            return;

        if (playSound)
            audio.PauseOut();

        paused = false;
        pauseMenuLease.Dispose();
        matchLease = controls.MatchContext.Acquire();
        NodesRemove(ui.Default.Root, pauseNode);
        pauseNode = default;
        ui.Mouse.Release();
    }
}
