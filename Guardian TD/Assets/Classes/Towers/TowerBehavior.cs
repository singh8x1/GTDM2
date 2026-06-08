using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// setting behaviour of tower yet to be decided
/// </summary>
public class TowerBehavior : MonoBehaviour
{

    public LayerMask EnemiesLayer;


    public Enemy Target;
    public Transform Crystal;

    public float Damage;
    public float Firerate;
    public float Range;


    private float Delay;


    private IDamageMethod CurrentDamageMethodClass;
    // Start is called before the first frame update
    void Start()
    {
        // Try to get the damage method behavior attached to this tower (e.g., Laser, Missle, Standard)
        CurrentDamageMethodClass = GetComponent<IDamageMethod>();

        if(CurrentDamageMethodClass == null)
        {
            Debug.LogError("Towers: NO DAMGE CLAASS ATACHED TO GIVEN TOWER");
        }

        else
        {
            // Initialize the damage class with the tower's stats
            CurrentDamageMethodClass.Init(Damage, Firerate);
        }
        Delay = 1 / Firerate;
    }

    public void Tick()
    {
        // Tell the damage class to try and process damage this tick
        CurrentDamageMethodClass.DamageTick(Target);
        // Make the tower crystal face the active target
        if(Target != null)
        {
            Crystal.transform.rotation = Quaternion.LookRotation(Target.transform.position - transform.position);
        }
    }
}
