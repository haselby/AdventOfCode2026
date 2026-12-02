using System;

namespace AoC2026.day01;

public class IDAnalyzer
{
    private string[] lines;

    private SortedDictionary<int,int> idCounter = new SortedDictionary<int, int>();
    public IDAnalyzer(string[] lines)
    {
        this.lines = lines;
    }

    public void LoadInput(){
        foreach (var line in lines)
        {
            int itemID = int.Parse(line);

            if (idCounter.ContainsKey(itemID))
            {
                idCounter[itemID] = idCounter[itemID] + 1; 
            }
            else
            {
                idCounter.Add(itemID, 1);
            }
            
        }

    }

    public void PrintIdCounter()
    {
        foreach (KeyValuePair<int,int> kvp in idCounter)
        {
                        Console.WriteLine("Key = {0}, Value = {1}", kvp.Key, kvp.Value);
        }
    }

    public int GetIdWithMaxOccurrences()
    {
            var maxKvp = idCounter.MaxBy(kvp => kvp.Value);
            int MaxId = maxKvp.Key;
            int MaxValue = maxKvp.Value;
            Console.WriteLine("MaxID Key = {0}, Value = {1}", maxKvp.Key, maxKvp.Value);
            return maxKvp.Value;

    }

    public int GetTopThreeIdsWithMaxOccurrences()
    {
        List<int> topThreeIds = idCounter
        .OrderByDescending(kvp => kvp.Value) // Sort by value highest to lowest
        .Take(3)                             // Grab the first 3 entries
        .Select(kvp => kvp.Key)              // Extract just the keys
        .ToList();                           // Execute into a List<string>

        foreach (var id in topThreeIds)
        {
            Console.WriteLine("Top Three ID Keys = {0}, Value = {1}", id, idCounter[id]);
        }

        return topThreeIds[0] * topThreeIds[1] * topThreeIds[2];
    }
        public int GetThreeLeastCommonIds()
    {
        List<int> topThreeIds = idCounter
        .OrderBy(kvp => kvp.Value) // Sort by value lowest to highest
        .Take(3)                             // Grab the first 3 entries
        .Select(kvp => kvp.Key)              // Extract just the keys
        .ToList();                           // Execute into a List<string>

        foreach (var id in topThreeIds)
        {
            Console.WriteLine("Three Least Common IDs Key = {0}, Value = {1}", id, idCounter[id]);
        }

        return topThreeIds[0] * topThreeIds[1] * topThreeIds[2];
    }
}
