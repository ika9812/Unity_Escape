using System;
using UnityEngine;

public class OrbCountModel
{
    public event Action<int,int> ChangeScore;

    public int CurrentOrb { get; private set; }

    public int MaxOrb { get; private set; }

    public bool IsGoalUnlicked => CurrentOrb >= MaxOrb;

    public OrbCountModel(int maxorb)
    {
        MaxOrb = maxorb;
        CurrentOrb = 0;
    }

    public void AddScore(int value = 1)
    {
        CurrentOrb += value;

        ChangeScore?.Invoke(CurrentOrb,MaxOrb);
    }
}
