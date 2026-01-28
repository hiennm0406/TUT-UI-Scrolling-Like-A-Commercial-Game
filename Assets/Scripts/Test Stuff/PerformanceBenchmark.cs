using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Diagnostics;

public class PerformanceBenchmark : MonoBehaviour
{
    private void Start()
    {
        TestPerformance();
    }

    private void TestPerformance()
    {
        Stopwatch _stopwatch = Stopwatch.StartNew();
        _stopwatch.Start();

        //GameObject.FindGameObjectsWithTag("Chain");
        RunFunctionToTest();

        _stopwatch.Stop();

        //get the elapsedTime In Milliseconds
        long elapsedMilliseconds = _stopwatch.ElapsedMilliseconds;
        long elapsedTicks = _stopwatch.ElapsedTicks;

        print($"Elapsed Time in milliseconds: {elapsedMilliseconds}");
        print($"Elapsed Time in ticks: {elapsedTicks}");
    }

    private void RunFunctionToTest()
    {
        int numberOfIterations = 50000;

        int counter = 0;
        while(counter < numberOfIterations)
        {
            GameObject obj = GameObject.FindGameObjectWithTag("Chain");
            counter++;
        }
    }
}
