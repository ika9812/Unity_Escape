using System;
using UnityEngine;

public class HPModel 
{
    public event Action<int,int> HpUpdate;

    public int CurrentHP { get; private set; }

    public int MaxHP { get; private set; }

    public HPModel(int hp = 100)
    {
       MaxHP = hp;
       CurrentHP = hp;
    }
    
    /// <summary>
    /// ダメージを受ける
    /// </summary>
    /// <param name="damage">ダメージ量</param>
    public void TakeDamage(int damage)
    {
        CurrentHP -= damage;
        CurrentHP = Math.Max(0,CurrentHP);

        HpUpdate?.Invoke(CurrentHP, MaxHP);
    }

    /// <summary>
    /// 回復
    /// </summary>
    /// <param name="amount">回復量</param>
    public void Heal(int amount)
    {
        CurrentHP += amount;
        CurrentHP = Math.Min(CurrentHP, MaxHP);

        HpUpdate?.Invoke(CurrentHP, MaxHP);
    }
}
