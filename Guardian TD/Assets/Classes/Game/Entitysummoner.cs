using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Entitysummoner : MonoBehaviour
{
    /** \List to know which enemies are in game */
    public static List<Enemy> EnemiesInGame;
    /** \Dictionary to call game object that is enemy prefabs */
    public static Dictionary<int, GameObject> EnemyPrefabs;
    public static Dictionary<Transform, Enemy> EnemyTransformPairs;
    public static List<Transform> EnemiesInGameTransform;
    /** \Dictionary to Queue enemy object pool */
    public static Dictionary<int, Queue<Enemy>> EnemyObjectPools;
    /** \Variable to see if the enemies spawn is intialized*/
    private static bool IsIntialized;

   

    public static void Init()
    {
       if (!IsIntialized)
        {
            EnemyTransformPairs = new Dictionary<Transform, Enemy>();
            /** \Getting enemy from dictionary */
            EnemyPrefabs = new Dictionary<int, GameObject>();
            /** \creating enemy object pool */
            EnemyObjectPools = new Dictionary<int, Queue<Enemy>>();

            EnemiesInGameTransform = new List<Transform>();
            /** \to check enemies that are present in game */
            EnemiesInGame = new List<Enemy>();


            // Load all enemy scriptable objects from the Resources folder
            Enemiessummondata[] Enemies = Resources.LoadAll<Enemiessummondata>("Enemies");
            //Debug.Log(Enemies[0].name);
            // Populate the prefabs dictionary and initialize an object pool queue for each enemy type
            foreach (Enemiessummondata enemy in Enemies)
            {
                EnemyPrefabs.Add(enemy.EnemyID, enemy.EnemyPrefab);
                EnemyObjectPools.Add(enemy.EnemyID, new Queue<Enemy>());
            }
            IsIntialized = true;
       }
    
        else
       {
            Debug.Log("Already intialized");
        }
    }
    /// <summary>
    /// Fuction to summon enemy using enemy ID into game using enemyprefabs
    /// </summary>
    /// <param name="EnemyID"> Passed on enemyID which is unique to each enemy </param>
    /// <returns></returns>
    public static Enemy SummonEnemy(int EnemyID)
    {
        /** \To check the summoned enemy in game */
        Enemy SummonedEnemy = null;
        // Check if the requested enemy ID exists in the loaded prefabs
        if (EnemyPrefabs.ContainsKey(EnemyID))
        {

            Queue<Enemy> RefrencedQueue = EnemyObjectPools[EnemyID];

            // If an inactive enemy is available in the pool, reuse it (Dequeue)
            if (RefrencedQueue.Count > 0)
            {
                //deque
                SummonedEnemy = RefrencedQueue.Dequeue();
                SummonedEnemy.Init();

                SummonedEnemy.gameObject.SetActive(true);
            }
            else
            {
                // If the pool is empty, instantiate a new enemy object at the starting node
                //intiating
                GameObject NewEnemy = Instantiate(EnemyPrefabs[EnemyID], GameloopManager.NodePositions[0], Quaternion.identity);
                SummonedEnemy = NewEnemy.GetComponent<Enemy>();
                SummonedEnemy.Init();
            }
        }
        else
        {
            Debug.Log("Does not exis {EnemyID}");
            return null;
        }

        // Add the newly summoned (or reused) enemy to active tracking lists and dictionaries
        EnemiesInGame.Add(SummonedEnemy);
         EnemiesInGameTransform.Add(SummonedEnemy.transform);
       // if (!EnemyTransformPairs.ContainsKey(SummonedEnemy.transform))
       EnemyTransformPairs.Add(SummonedEnemy.transform, SummonedEnemy);
        SummonedEnemy.ID = EnemyID;
        return SummonedEnemy;
    }

   /// <summary>
   /// To intiate removing enemy once health is 0
   /// </summary>
   /// <param name="EnemyToRemove"></param>
   public static void RemoveEnemy(Enemy EnemyToRemove)
    {
        // Enqueue the enemy back into its respective object pool for future reuse
        EnemyObjectPools[EnemyToRemove.ID].Enqueue(EnemyToRemove);
        // Deactivate the enemy object in the scene
        EnemyToRemove.gameObject.SetActive(false);

        EnemyTransformPairs.Remove(EnemyToRemove.transform);
        EnemiesInGameTransform.Remove(EnemyToRemove.transform);
        EnemiesInGame.Remove(EnemyToRemove);

    }
}
