using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using System;
using Unity.VisualScripting;

public class attackDelegation : NetworkBehaviour
{
    
    
    [NonSerialized] public HashSet<GameObject> playerList = new HashSet<GameObject>();
    
    public GameObject source;
    
    [SerializeField]public List<attackContext> attackContexts = new List<attackContext>();

    //[SerializeField]public attackContext currentContext;
    public void Start()
    {
        foreach (attackContext i in attackContexts)
        {
            foreach(GameObject j in i.listOfAttacks)
            {
                j.GetComponent<attackMod>().c = i;
            }
        }
    }
    public bool checkAllActiveAttacks()
    {
        for (int i = 0; i<attackContexts.Count; i++)
        {
            if(isAttackActive(i)) return true;
        }
        return false;
    }
    public void Attack(int i)
    {
        attackContexts[i].performAttack();
    }
    public void Cancel(int i)
    {
        attackContexts[i].cancelAttack();
    }
    public float AttackRange(int i)
    {
        return attackContexts[i].attackAbSRange;
    }
    public bool isAttackActive(int i)
    {
        return attackContexts[i].isAttacking;
    }
    

    
    
    
    
    [Serializable]
    public class attackContext
    {
        public attackDelegation f;
        public float currentTime;
        public GameObject attackMarker;
        public float attackAbSRange;
        public List<GameObject> listOfAttacks;
        public bool isAttacking;
        public void performAttack()
        {
            currentTime = 0;
            foreach (GameObject attack in listOfAttacks)
            {
                attack.SetActive(true);
            }
            isAttacking = true;
            while (isAttacking)
            {
                isAttacking = attackMarker.activeInHierarchy;
                currentTime += Time.deltaTime;
            }
        }
        public void cancelAttack()
        {
            foreach (GameObject attack in listOfAttacks)
            {
                attack.SetActive(false);
            }
            isAttacking = false;
            
        }
    }
    
    
}

