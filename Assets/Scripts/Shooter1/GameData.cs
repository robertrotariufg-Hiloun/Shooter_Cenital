
using System;
using UnityEngine;
using System.Collections.Generic;

[Serializable]
public class GameData 
{
    [SerializeField] float playerHealth;
    [SerializeField] float playerHealthMax;
    [SerializeField] List <Weapon> weapons;
    [SerializeField] int weaponIndex;


    public float CurrentLife 
    {
        get { return playerHealth; }
        set { playerHealth = value; }

    }
    public float Maxhealth
    {
        get { return playerHealthMax; }
        set { playerHealthMax = value; }

    }
    public List<Weapon> Weapons
    {

        get { return weapons; }
        set {  weapons = value; }
        
    } 

    public int WeaponIndex
    {
        get { return weaponIndex; }
        set { weaponIndex = value; }
    }

}
