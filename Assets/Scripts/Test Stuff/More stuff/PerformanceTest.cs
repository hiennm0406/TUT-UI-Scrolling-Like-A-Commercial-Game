using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Diagnostics;

public class PerformanceTest : MonoBehaviour
{
    private void Start()
    {
        TestPerformance();
    }

    private void TestPerformance()
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        stopwatch.Start();

        FunctionToTest();

        stopwatch.Stop();

        long elapsedTimeMilliseconds = stopwatch.ElapsedMilliseconds;
        long elapsedTicks = stopwatch.ElapsedTicks;

        print($"Elapsed time in milliseconds : {elapsedTimeMilliseconds}");
        print($"Elapsed ticks : {elapsedTicks}");
    }

    private void FunctionToTest()
    {
        int numberOfIterations = 50000;

        int counter = 0;
        while(counter < numberOfIterations)
        {
            counter++;
            GameObject.FindGameObjectWithTag("Chain");
        }

    }
}
