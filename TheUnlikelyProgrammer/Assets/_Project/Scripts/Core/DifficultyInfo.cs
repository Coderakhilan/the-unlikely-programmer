namespace Unlikely.Core
{
    /// <summary>
    /// What each difficulty changes The story, puzzles and endings are the same on all four.
    ///   Vibe:     Unlikely + The Theory of Everything, future Donnie's full guide (B to read; never leaves his pockets).
    ///   Unlikely: the standard game.
    ///   Likely:   computers aren't safe: an office guard who sees Donnie on one throws him out. No hints on wrong answers
    ///             (the floor terminal's lessons still give them).
    ///   Leet:     Likely, and KODEX never teaches: no lessons, no Knowledge pages. Found clues still list.
    /// </summary>
    public static class DifficultyInfo
    {
        public static readonly Difficulty[] All = { Difficulty.Vibe, Difficulty.Unlikely, Difficulty.Likely, Difficulty.Leet };

        public static string Name(Difficulty d)
        {
            switch (d)
            {
                case Difficulty.Vibe: return "Vibe Programmer";
                case Difficulty.Likely: return "Likely Programmer";
                case Difficulty.Leet: return "Leet Programmer";
                default: return "Unlikely Programmer";
            }
        }

        public static string Blurb(Difficulty d)
        {
            switch (d)
            {
                case Difficulty.Vibe:
                    return "The standard game, plus a book in your pocket: The Theory of Everything, written by future Donnie. "
                         + "Every solution, every ending, step by step. Press B to read it.";
                case Difficulty.Likely:
                    return "Computers aren't safe any more: if a guard sees you on one, you're out. "
                         + "Watch the patrols, pick your moment. And no hints when a query is wrong.";
                case Difficulty.Leet:
                    return "Likely, and KODEX doesn't teach. No lessons, no Knowledge pages, no hints. "
                         + "It still lists the clues you find. The SQL is up to you.";
                default:
                    return "The standard game. KODEX teaches you, computers are safe once you're on them.";
            }
        }

        public static bool KodexHelps(Difficulty d) => d != Difficulty.Leet;
        public static bool GuardsWatchComputers(Difficulty d) => d == Difficulty.Likely || d == Difficulty.Leet;
        public static bool WrongAnswerHints(Difficulty d) => d == Difficulty.Vibe || d == Difficulty.Unlikely;
        public static bool HasTheory(Difficulty d) => d == Difficulty.Vibe;

        public static bool KodexHelps() => KodexHelps(GameState.Difficulty);
        public static bool GuardsWatchComputers() => GuardsWatchComputers(GameState.Difficulty);
        public static bool WrongAnswerHints() => WrongAnswerHints(GameState.Difficulty);
        public static bool HasTheory() => HasTheory(GameState.Difficulty);
    }
}
