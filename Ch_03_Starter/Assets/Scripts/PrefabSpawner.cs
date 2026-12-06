using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrefabSpawner : MonoBehaviour
{
    public BaseEnemy OgrePrefab;
    public BaseEnemy AshKnightPrefab;
    private Factory<ICopy> factory = new Factory<ICopy>();

    private void Awake()
    {
        factory["Ogre"] = OgrePrefab;
        factory["Knight"] = AshKnightPrefab;
    }

    private void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            BaseEnemy clone = null;
            var random = Random.Range(1, 3);

            switch (random)
            {
                case 1:
                    clone = (BaseEnemy)factory["Ogre"].Copy(transform);
                    break;
                case 2:
                    clone = (BaseEnemy)factory["Knight"].Copy(transform);
                    break;
            }

            if (clone)
            {
                clone.Attack();
            }    
        }


    }




}
