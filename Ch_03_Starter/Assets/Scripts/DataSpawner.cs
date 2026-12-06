using System.Collections;
using System.Collections.Generic;
using System.Security.Principal;
using UnityEngine;

public class DataSpawner : MonoBehaviour
{
    void Start()
    {
        // создаем новый экземпл€р factory, хран€щий значени€ IPrototype
        Factory<IPrototype> factory = new Factory<IPrototype>();

        // инициализруем и добавл€ем два экземпл€ра enemy в фабрику
        // с помощью ключей string
        factory["Ogre"] = new Enemy(10, "RAWR", "Ogre", new Item("Poison Dart"));
        factory["Knight"] = new Enemy(15, "To Arms!", "Ash Knight", new Item("Shuriken"));

        // запрашиваем у фабрики экземпл€ры обоих базовых врагов
        // и выполн€ем их глубокое копирование
        IPrototype ogrePrototype = (Enemy)factory["Ogre"].DeepClone();
        IPrototype knightPrototype = (Enemy)factory["Knight"].DeepClone();

        // выводим в консоль свойства обоих клонированных врагов
        if (ogrePrototype is Enemy ogreEnemy)
        {
            ogreEnemy.Print();
        }

        if (knightPrototype is Enemy knightEnemy)
        {
            knightEnemy.Print();
        }




        /*
        Enemy ogre = new Enemy(10, "RAWR", "Ogre", new Item("Poison dart"));
        ogre.Print();

        IPrototype clonedPrototype = ogre.DeepClone();

        if (clonedPrototype is Enemy clonedEnemy)
        {
            clonedEnemy.Print();

            ogre.Name = "Monstrous Ogre";
            ogre.Damage = 30;

            ogre.Item.Name = "Potion";

            ogre.Print();
            clonedEnemy.Print();
        }

        else
        {
            Debug.Log("Failed to clone ogre. Cloned object is not an Enemy...");
        }
        */
        
    }

}