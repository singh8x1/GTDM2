using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserDamage : MonoBehaviour, IDamageMethod
{

    [SerializeField] private Transform LaserPivot;
    [SerializeField] private LineRenderer LaserRenderer;

    private float Damage;
    private float Firerate;
    private float Delay;

    public void Init(float Damage, float Firerate)
    {
        this.Damage = Damage;
        this.Firerate = Firerate;
        Delay = 1f / Firerate;
    }
    public void DamageTick(Enemy Target)
    {
        if (Target)
        {
            // Render the laser beam from tower to target
            LaserRenderer.enabled = true;
            LaserRenderer.SetPosition(0, LaserPivot.position);
            LaserRenderer.SetPosition(1, Target.RootPart.position);

            // Wait for fire rate delay
            if (Delay > 0f)
            {
                Delay -= Time.deltaTime;
                return;
            }

            // Apply laser damage by queuing it in the gameloop
            GameloopManager.EnqueueDamageData(new EnemyDamageData(Target, Damage, Target.DamageResistance));


            Delay = 1f / Firerate;
            return;
        }
        // Turn off laser when no target
        LaserRenderer.enabled = false;
    }
}
