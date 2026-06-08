using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public interface IDamageMethod
{
    public void DamageTick(Enemy Target);
    public void Init(float Damage, float Firerate);
}

public class StandardDamage : MonoBehaviour, IDamageMethod
{
    private float Damage;
    private float Firerate;
    private float Delay;

    public void Init(float Damage, float Firerate)
    {
        // Setup initial stats for StandardDamage
        this.Damage = Damage;
        this.Firerate = Firerate;
        Delay = 1f / Firerate;
    }
    public void DamageTick(Enemy Target)
    {
        if (Target)
        {
            // Wait for fire rate delay
            if (Delay > 0f)
            {
                Delay -= Time.deltaTime;
                return;
            }

            // Apply standard damage by queuing it in the gameloop
            GameloopManager.EnqueueDamageData(new EnemyDamageData(Target, Damage, Target.DamageResistance));


            Delay = 1f / Firerate;
        }
        
    }
    
}
