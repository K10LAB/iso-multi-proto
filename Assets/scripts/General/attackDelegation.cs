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
    public void Update()
    {
        foreach (attackContext i in attackContexts)
        {
            if (i.isAttacking)
            {
                i.currentTime+=Time.deltaTime;
                foreach(GameObject j in i.listOfAttacks)
                {
                    if (j.activeSelf)break;
                    i.isAttacking = false;
                }
            } else i.currentTime = 0;
            
        }
    }
    
    
    [Serializable]
    public class attackContext
    {
        public attackDelegation f;
        public float currentTime;
        
        public float attackAbSRange;
        public List<GameObject> listOfAttacks;
        public List<float> attackTimes;
        public bool isAttacking;
        public void performAttack()
        {
            
            foreach (GameObject attack in listOfAttacks)
            {
                attack.SetActive(true);
            }
            isAttacking = true;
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

