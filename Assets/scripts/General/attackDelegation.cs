using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;
using System;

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
            foreach(attackMod j in i.listOfAttacks)
            {
                j.c = i;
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
                foreach(attackMod j in i.listOfAttacks)
                {
                    j.onUpdate();
                    if (j.controlPoint.activeSelf)break;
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
        public List<attackMod> listOfAttacks;
        public List<float> attackTimes;
        public bool isAttacking;
        public void performAttack()
        {
            
            foreach (attackMod attack in listOfAttacks)
            {
                attack.controlPoint.SetActive(true);
                attack.OnActive();
            }
            isAttacking = true;
        }
        public void cancelAttack()
        {
            foreach (attackMod attack in listOfAttacks)
            {
                attack.controlPoint.SetActive(false);
            }
            isAttacking = false;
        }
    }
    [Serializable]
    public class attackMod
    {
        public GameObject playerFocus;
        public GameObject visMask;
        public GameObject visSprite;
        public GameObject controlPoint;
        public attackDelegation.attackContext c;
        public float timeBeforeAttack;
        public float timeBeforeTelegraph;
        public float trackingTime;
    
        public float trackSpeed;
        public Vector2 spawnPoint;
        public int currentAttackInt;

        public enum Shape
        {
            Aoe,
            Melee,
            Range,
        }
        public bool spawnAtSourceOrPlayer;
        public Shape attackShape;
    
        public enum Target
        {
            Cycles,
            Closest,
            Farthest,
            Lowest,
            Highest,
        }
        public Target attackTarget;

   
        public float spreadSpawn;
        public void OnActive()
        {
        
            controlPoint.transform.localRotation = Quaternion.Euler(0, 0, -faceDirChange(playerFocusChange().transform.position));
            switch (attackShape)
            {
                case Shape.Aoe:
                visMask.transform.localScale = Vector2.zero;
                visMask.transform.localPosition = Vector2.zero;
                break;
                case Shape.Melee:
                visMask.transform.localScale = new Vector2 (1, 1);
                visMask.transform.localPosition = new Vector2 (0, -1);
                break;
                case Shape.Range:
                visMask.transform.localScale = new Vector2 (1, 0);
                visMask.transform.localPosition = Vector2.zero;
                break;
            }
        
            Vector2 spreadOfSpawn = UnityEngine.Random.insideUnitCircle * spreadSpawn;
            if (spawnAtSourceOrPlayer)
            {
                controlPoint.transform.localPosition = spreadOfSpawn;
            
            }
            else
            {
                controlPoint.transform.position = spreadOfSpawn;
                controlPoint.transform.position += playerFocus.transform.position;
            }
        
            currentAttackInt = 0;
        
        }

        public GameObject playerFocusChange()
        {
            switch (attackTarget)
            {
                case Target.Cycles:
                break;
                case Target.Closest:
                return closestPlayer();
                case Target.Farthest:
                break;
                case Target.Lowest:
                break;
            }
            return null;
        }

   

        public void onUpdate()
        {
            float time = Mathf.Max(0, (c.currentTime-timeBeforeTelegraph)/timeBeforeAttack);
            if (time >= 1)
            {
                controlPoint.gameObject.SetActive(false);
            }
            float scaleX = visMask.transform.localScale.x;
            float scaleY = visMask.transform.localScale.y;
            visMask.transform.localScale = new Vector2(Mathf.Max(scaleX,time), Mathf.Max(scaleY,time));
            float posY = visMask.transform.localPosition.y;
            visMask.transform.localPosition = new Vector2(0, Mathf.Min(0,-1 + time));
            if (time < trackingTime)
            {
                if (spawnAtSourceOrPlayer)
                {
                    controlPoint.transform.rotation = Quaternion.Lerp(controlPoint.transform.rotation, Quaternion.Euler(0, 0, -faceDirChange(playerFocusChange().transform.position)), trackSpeed * Time.deltaTime);
                } else
                {
                    controlPoint.transform.position = Vector2.Lerp(controlPoint.transform.position, playerFocusChange().transform.position, trackSpeed * Time.deltaTime);
                }
            }
        
        }
        /*
        public void spawnAttack()
        {

            GameObject g = Instantiate(attackProj, controlPoint.transform.position, controlPoint.transform.rotation);
            ProjectileMovement p = g.GetComponent<ProjectileMovement>();
            p.range = controlPoint.transform.localScale.y;
            p.source = c.f.source;
            p.SetProjectileDirection(controlPoint.transform.rotation);
            NetworkObject f = g.GetComponent<NetworkObject>();
            f.Spawn();
        }
        */
    

        public GameObject closestPlayer()
        {

            if(c.f.playerList.Count !=0){
                float closeDistance = float.MaxValue;
                foreach (GameObject player in c.f.playerList)
                {
                    float distanceToPlayer = Vector2.Distance(controlPoint.transform.position, player.transform.position);
                    if (distanceToPlayer <= closeDistance)
                    {
                        playerFocus = player;
                        closeDistance = distanceToPlayer;
                    }
                }
            }
            return playerFocus;
        
        }

        public float faceDirChange(Vector2 flatDir)
        {
        
            flatDir -= new Vector2(controlPoint.transform.position.x, controlPoint.transform.position.y);
            float mathDir = Mathf.Atan2(flatDir.x, flatDir.y) * Mathf.Rad2Deg;
            if (mathDir < 0)
            {
                return 360f + mathDir;
            } else return mathDir;
        }
        
    }
    
}

