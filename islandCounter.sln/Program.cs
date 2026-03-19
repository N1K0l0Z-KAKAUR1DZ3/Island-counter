
internal class Program
{


    static void Main()
    {
        int min = 10;
        int max = 15;
        int islandRarity = 5;

        int height = Random.Shared.Next(min, max);
        int width = Random.Shared.Next(min, max);

        IsLandCounter.GenerateSea(height, width, islandRarity);
        
        int islandCount = IsLandCounter.GetIslandCount();
        if (islandCount > 1)
        {
            Console.WriteLine($"There are {islandCount} islands");
        }
        else if (islandCount == 1)
        {
            Console.WriteLine($"There is only {islandCount} island");
        }
        else
        {
            Console.WriteLine("There are no islands");
        }
    }
}
