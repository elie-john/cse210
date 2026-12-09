
namespace EternalQuest;

class Program
{
    static void Main(string[] args)
    {
        // CREATIVE FEATURES THAT EXCEED THE CORE REQUIREMENTS:
        //
        // 1. LEVELING SYSTEM:
        // Players earn one new level for every 500 points.
        // This encourages users to continue completing their goals.
        //
        // 2. ACHIEVEMENT BADGES:
        // Players unlock badges at 100, 500, 1000, and 2500 points.
        // The badges are Beginner Achiever, Dedicated Adventurer,
        // Eternal Champion, and Master of the Quest.
        //
        // 3. LEVEL-UP NOTIFICATIONS:
        // The program congratulates players when they reach a new level.
        //
        // These features introduce gamification and make the program
        // more engaging while encouraging consistent personal growth.

        GoalManager manager = new GoalManager();

        manager.Start();
    }
}
