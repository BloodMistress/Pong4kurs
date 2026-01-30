using System.Collections.Generic;

public static class ResultsData
{
    public static int WinnerActor = -1;
    public static Dictionary<int, int> Scores;

    public static void SetWinner(int winner, Dictionary<int, int> scores)
    {
        WinnerActor = winner;
        Scores = new Dictionary<int, int>(scores);
    }
}
