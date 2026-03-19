
static class IsLandCounter
{
    public static int[,] Sea { get; private set; }
    public static int[][] IslandsOfCurrentExplorationCycle { get; private set; }
    public static int[][] IslandsOfLastExplorationCycle { get; private set; }
    public static int currentIndex { get; private set; }
    public static int islandCount { get; private set; }
    private static int GetNeighboursCount(int i, int j)
    {
        int count = 0;
        int verticalStartValue = -1,
        verticalEndValue = 2,
        horisontalStartValue = -1,
        horisontalEndValue = 2;

        if (i == 0 && j == 0) //top left
        {
            verticalStartValue = 0;
            verticalEndValue = 2;
            horisontalStartValue = 0;
            horisontalEndValue = 2;
        }
        else if (i == 0 && j == Sea.GetLength(1) - 1)//top right
        {
            verticalStartValue = 0;
            verticalEndValue = 2;
            horisontalStartValue = -1;
            horisontalEndValue = 1;
        }
        else if (i == Sea.GetLength(0) - 1 && j == 0)//bottom left
        {
            verticalStartValue = -1;
            verticalEndValue = 1;
            horisontalStartValue = 0;
            horisontalEndValue = 2;
        }
        else if (i == Sea.GetLength(0) - 1 && j == Sea.GetLength(1) - 1)//bottom right
        {
            verticalStartValue = -1;
            verticalEndValue = 1;
            horisontalStartValue = -1;
            horisontalEndValue = 1;
        }
        else if (i == 0)//top
        {
            verticalStartValue = 0;
            verticalEndValue = 2;
        }
        else if (i == Sea.GetLength(0) - 1)//bottom
        {
            verticalStartValue = -1;
            verticalEndValue = 1;
        }
        else if (j == 0)//left
        {
            horisontalStartValue = 0;
            horisontalEndValue = 2;
        }
        else if (j == Sea.GetLength(1) - 1)//right
        {
            horisontalStartValue = -1;
            horisontalEndValue = 1;
        }

        for (int a = verticalStartValue; a < verticalEndValue; a++)
        {
            for (int b = horisontalStartValue; b < horisontalEndValue; b++)//check around the island
            {
                if (a == 0 && b == 0) //to only check the neighbours and not the island its checking around
                {
                    continue;
                }
                if (Sea[i + a, j + b] == 1)//if found island nearby
                {
                    Sea[i + a, j + b] = 3;
                    count++;
                }
            }
        }

        return count;
    }
    private static int[][] GetNeighbours(int i, int j)
    {
        int length = GetNeighboursCount(i, j);
        UndoCheckMarks();

        int[][] neighboursCoordinates = new int[length][];
        for (int indexer = 0; indexer < length; indexer++)
        {
            neighboursCoordinates[indexer] = new int[2];
        }

        int verticalStartValue = -1,
        verticalEndValue = 2,
        horisontalStartValue = -1,
        horisontalEndValue = 2,
        newDiscoveredIslandCount = 0;

        if (i == 0 && j == 0) //top left
        {
            verticalStartValue = 0;
            verticalEndValue = 2;
            horisontalStartValue = 0;
            horisontalEndValue = 2;
        }
        else if (i == 0 && j == Sea.GetLength(1) - 1)//top right
        {
            verticalStartValue = 0;
            verticalEndValue = 2;
            horisontalStartValue = -1;
            horisontalEndValue = 1;
        }
        else if (i == Sea.GetLength(0) - 1 && j == 0)//bottom left
        {
            verticalStartValue = -1;
            verticalEndValue = 1;
            horisontalStartValue = 0;
            horisontalEndValue = 2;
        }
        else if (i == Sea.GetLength(0) - 1 && j == Sea.GetLength(1) - 1)//bottom right
        {
            verticalStartValue = -1;
            verticalEndValue = 1;
            horisontalStartValue = -1;
            horisontalEndValue = 1;
        }
        else if (i == 0)//top
        {
            verticalStartValue = 0;
            verticalEndValue = 2;
        }
        else if (i == Sea.GetLength(0) - 1)//bottom
        {
            verticalStartValue = -1;
            verticalEndValue = 1;
        }
        else if (j == 0)//left
        {
            horisontalStartValue = 0;
            horisontalEndValue = 2;
        }
        else if (j == Sea.GetLength(1) - 1)//right
        {
            horisontalStartValue = -1;
            horisontalEndValue = 1;
        }


        for (int a = verticalStartValue; a < verticalEndValue; a++)
        {
            for (int b = horisontalStartValue; b < horisontalEndValue; b++)//check around the island
            {
                if (a == 0 && b == 0) //to only check the neighbours and not the island its checking around
                {
                    continue;
                }
                if (Sea[i + a, j + b] == 1)//if found island nearby
                {
                    Sea[i + a, j + b] = 2;//make that island a 2
                    neighboursCoordinates[newDiscoveredIslandCount][0] = i + a;
                    neighboursCoordinates[newDiscoveredIslandCount][1] = j + b;//save its coordinates in a single use massive
                    newDiscoveredIslandCount++; //increase the count of the number of the island
                }
            }
        }

        return neighboursCoordinates;
    }
    private static void UndoCheckMarks()
    {
        for (int i = 0; i < Sea.GetLength(0); i++)
        {
            for (int j = 0; j < Sea.GetLength(1); j++)
            {
                if (Sea[i, j] == 3)
                {
                    Sea[i, j] = 1;
                }
            }
        }
    }
    private static void SaveCoordinates(int[][] coordinates)
    {

        for (int indexer = 0; indexer < coordinates.Length; indexer++)// move the coordinates from the single use massive to the main 2 massive
        {
            IslandsOfCurrentExplorationCycle[indexer + currentIndex][0] = coordinates[indexer][0];
            IslandsOfCurrentExplorationCycle[indexer + currentIndex][1] = coordinates[indexer][1];
        }
        currentIndex += coordinates.Length;
    }
    private static int GetNumberOfNeighboursOfExploredIslands()
    {
        int count = 0;
        for (int i = 0; i < IslandsOfLastExplorationCycle.Length; i++)
        {
            count += GetNeighboursCount(IslandsOfLastExplorationCycle[i][0], IslandsOfLastExplorationCycle[i][1]);
        }
        UndoCheckMarks();

        return count;
    }

    public static void GenerateSea(int height, int width, int islandRarity)
    {
        Sea = new int[height, width];
        for (int i = 0; i < Sea.GetLength(0); i++)
        {
            for (int j = 0; j < Sea.GetLength(1); j++)
            {
                Sea[i, j] = Random.Shared.Next(10) > islandRarity ? 1 : 0;
            }
        }


        for (int i = 0; i < Sea.GetLength(0); i++)
        {
            for (int j = 0; j < Sea.GetLength(1); j++)
            {
                if (Sea[i, j] == 0)
                {
                    Console.BackgroundColor = ConsoleColor.Blue;
                }
                else
                {
                    Console.BackgroundColor = ConsoleColor.Green;
                }

                Console.Write($" {Sea[i, j]} ");
            }

            Console.WriteLine();
        }
        Console.ResetColor();
    }
    public static int GetIslandCount()
    {
        for (int i = 0; i < Sea.GetLength(0); i++)
        {
            for (int j = 0; j < Sea.GetLength(1); j++)
            {

                if (Sea[i, j] == 1)
                {
                    Sea[i, j] = 2;

                    int neighboursCount = GetNeighboursCount(i, j);
                    UndoCheckMarks();

                    if (neighboursCount > 0)
                    {
                        int[][] neighbours = GetNeighbours(i, j);

                        IslandsOfLastExplorationCycle = new int[neighboursCount][];

                        for (int indexer = 0; indexer < neighboursCount; indexer++)
                        {
                            IslandsOfLastExplorationCycle[indexer] = new int[2];
                            IslandsOfLastExplorationCycle[indexer][0] = neighbours[indexer][0];
                            IslandsOfLastExplorationCycle[indexer][1] = neighbours[indexer][1];
                        }
                        int numberOfExploredIslandsNeighbours = GetNumberOfNeighboursOfExploredIslands();
                        while (numberOfExploredIslandsNeighbours > 0)
                        {
                            IslandsOfCurrentExplorationCycle = new int[numberOfExploredIslandsNeighbours][];

                            for (int indexer = 0; indexer < IslandsOfCurrentExplorationCycle.Length; indexer++)
                            {
                                IslandsOfCurrentExplorationCycle[indexer] = new int[2];
                            }

                            for (int indexer = 0; indexer < IslandsOfLastExplorationCycle.Length; indexer++)
                            {
                                SaveCoordinates(GetNeighbours(IslandsOfLastExplorationCycle[indexer][0], IslandsOfLastExplorationCycle[indexer][1]));
                            }

                            IslandsOfLastExplorationCycle = IslandsOfCurrentExplorationCycle;
                            currentIndex = 0;
                            numberOfExploredIslandsNeighbours = GetNumberOfNeighboursOfExploredIslands();
                        }
                        islandCount++;
                    }
                    else
                    {
                        islandCount++;
                    }
                }
            }
        }
        return islandCount;
    }
}