using System;
using Microsoft.VisualBasic;

namespace AoC2026.day02;

public class Robot
{
    private char initialPosition;
    private char[] program;
    
    public Robot(char initialPosition, char[] program)
    {
        this.initialPosition = initialPosition;
        this.program = program;       
    }

    public int CalculateTotalDistance()
    {
        char currentPosition = initialPosition;
        int accumulatedDistance = 0;

        foreach (var newPosition in program)
        {
            accumulatedDistance = accumulatedDistance + CalculateIncrementalDistance(currentPosition, newPosition);
            currentPosition = newPosition;
        }

        // finalPosition = currentPosition

        return accumulatedDistance;
    }

    private static int CalculateIncrementalDistance (char currentPosition, char newPosition)
    {
        // red (r), orange (o), yellow (y), green (g), blue (b), and violet (v)
        String ruler = "roygbvroygbv";
        
        //Console.WriteLine(currentPosition + ", " + newPosition);
        
        int indexCurrentPosition = ruler.IndexOf(currentPosition);
        int indexNewPosition = ruler.IndexOf(newPosition);

        if (indexCurrentPosition < indexNewPosition)
        {
            return indexNewPosition - indexCurrentPosition;
        }
        else
        {
            return indexNewPosition + 6 - indexCurrentPosition;
        }
    }

}
