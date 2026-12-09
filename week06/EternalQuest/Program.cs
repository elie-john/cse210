
using System;

namespace EternalQuest;

class Program
{
    static void Main(string[] args)
    {
        // CREATIVE FEATURES:
        // This program goes beyond the basic requirements by introducing
        // a leveling system and achievement badges.
        //
        // Players gain one level for every 500 points earned.
        // They also unlock achievement badges at 100, 500, 1000,
        // and 2500 points.
        //
        // These features make goal tracking more exciting by rewarding
        // consistent effort and encouraging players to continue
        // progressing toward their personal and spiritual goals.

        GoalManager manager = new GoalManager();

        manager.Start();
    }
}
