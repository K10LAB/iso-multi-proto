using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;
using System;
using Unity.VisualScripting;
using UnityEngine.UIElements;

public class attackDelegation : NetworkBehaviour
{


    [NonSerialized] public HashSet<GameObject> playerList = new HashSet<GameObject>();

    public GameObject source;

    [SerializeField] public List<attackContext> attackContexts = new List<attackContext>();

    //[SerializeField]public attackContext currentContext;
    public void Awake()
    {
        foreach (attackContext i in attackContexts)
        {
            i.f = this;
            //i.currentTime = -i.coolDown;
            foreach (attackMod j in i.listOfAttacks)
            {
                j.c = i;
            }
        }
    }
    public void Update()
    {
        foreach (attackContext i in attackContexts)
        {
            if (i.currentTime < 0)
            {
                i.currentTime += Time.deltaTime;
            }else if (i.isAttacking)
            {
                i.currentTime += Time.deltaTime;
                bool attackCheck = false;
                foreach (attackMod j in i.listOfAttacks)
                {
                    j.onUpdate();
                    if(j.controlPoint.activeSelf)attackCheck = true;
                }
                if (!attackCheck)
                {
                    i.currentTime = -i.coolDown;
                }
                i.isAttacking = attackCheck;
        
            } else i.currentTime = 0;
        }
    }




}

[Serializable]
public class attackContext
{
    [NonSerialized] public attackDelegation f;
    public float currentTime;
    
    public float coolDown;

    public float attackAbSRange;
    public List<attackMod> listOfAttacks;
    public List<float> attackTimes;
    public bool isAttacking;
    public void performTelegraph()
    {

        foreach (attackMod attack in listOfAttacks)
        {
            attack.controlPoint.SetActive(true);
            attack.OnActive();
        }
        isAttacking = true;
    }
    public void performAttack()
    {
        foreach (attackMod tele in listOfAttacks)
        {
            tele.performAttack();
        }
    }
    public void cancelTelegraph()
    {
        foreach (attackMod attack in listOfAttacks)
        {
            
            attack.controlPoint.SetActive(false);
            
        }
        isAttacking = false;
    }
}
public enum Target
{
    Cycles,
    Closest,
    Farthest,
    Lowest,
    Highest,
}
public enum Shape
{
    Aoe,
    Melee,
    Range,
}

[Serializable]
public class attackMod
{
    public GameObject playerFocus;
    private GameObject visMask;
    public GameObject attackProj;
    public GameObject pivotPoint;
    public GameObject controlPoint;
    public bool unInterruptable;
    public bool setPlace;

    [NonSerialized] public attackContext c;
    public float timeBeforeAttack;
    public float timeBeforeTelegraph;
    public float trackingTime;

    public float trackSpeed;
    public Vector2 spawnPoint;

    public bool spawnAtSourceOrPlayer;
    public Shape telegraphShape;


    public Target telegraphTarget;



    public float spreadSpawn;
    public void OnActive()
    {
        if(pivotPoint==null)pivotPoint = controlPoint;
        visMask = controlPoint.transform.GetChild(0).GetChild(0).gameObject;
        switch (telegraphShape)
        {
            case Shape.Aoe:
                visMask.transform.localScale = Vector2.zero;
                visMask.transform.localPosition = Vector2.zero;
                break;
            case Shape.Melee:
                visMask.transform.localScale = new Vector2(1, 1);
                visMask.transform.localPosition = new Vector2(0, -1);
                break;
            case Shape.Range:
                visMask.transform.localScale = new Vector2(1, 0);
                visMask.transform.localPosition = Vector2.zero;
                break;
        }
        
        Vector2 spreadOfSpawn = UnityEngine.Random.insideUnitCircle * spreadSpawn;
        if (spawnAtSourceOrPlayer)
        {
            pivotPoint.transform.SetParent(c.f.source.transform);
            pivotPoint.transform.localPosition = spawnPoint + spreadOfSpawn;
            if(!setPlace)pivotPoint.transform.localRotation = Quaternion.Euler(0, 0, -faceDirChange(playerFocuss().transform.position));
        }
        else
        {
            pivotPoint.transform.SetParent(null);
            pivotPoint.transform.position = spreadOfSpawn + spawnPoint;
            pivotPoint.transform.position += c.f.source.transform.position;
            if(!setPlace)pivotPoint.transform.position += playerFocuss().transform.position;
        }
        
    }

    public GameObject playerFocuss()
    {
        switch (telegraphTarget)
        {
            case Target.Cycles:
                break;
            case Target.Closest:
                return playerFocus = closestPlayer(playerFocus);
                
            case Target.Farthest:
                return playerFocus = farthestPlayer(playerFocus);
                
            case Target.Lowest:
                break;
        }
        return playerFocus;
    }



    public void onUpdate()
    {
        //playerFocus = playerFocusChange();
        float time = Mathf.Max(0, (c.currentTime - timeBeforeTelegraph) / timeBeforeAttack);
        if (time >= 1)
        {
            performAttack();
            controlPoint.SetActive(false);
        }
        float scaleX = visMask.transform.localScale.x;
        float scaleY = visMask.transform.localScale.y;
        visMask.transform.localScale = new Vector2(Mathf.Max(scaleX, time), Mathf.Max(scaleY, time));
        visMask.transform.localPosition = new Vector2(0, Mathf.Min(0, -1 + time));
        
        if (time < trackingTime)
        {
            if (telegraphShape != Shape.Aoe)
            {
                pivotPoint.transform.rotation = Quaternion.Lerp(pivotPoint.transform.rotation, Quaternion.Euler(0, 0, -faceDirChange(playerFocuss().transform.position)), trackSpeed * Time.deltaTime);
            }
            else
            {
                pivotPoint.transform.position = Vector2.Lerp(pivotPoint.transform.position, playerFocuss().transform.position, trackSpeed * Time.deltaTime);
            }
        }
        

    }
    public void performAttack()
    {
        if (attackProj.scene.IsValid())
        {
            attackProj.SetActive(true);
            return;
        }
        GameObject g = UnityEngine.GameObject.Instantiate(attackProj, controlPoint.transform.position, controlPoint.transform.rotation);
        ProjectileMovement p = g.GetComponent<ProjectileMovement>();
        p.range = controlPoint.transform.localScale.y;
        p.SetProjectileDirection(controlPoint.transform.rotation);
        NetworkObject f = g.GetComponent<NetworkObject>();
        f.Spawn();
    }
    

    public GameObject closestPlayer(GameObject j)
    {

        if (c.f.playerList.Count != 0)
        {
            float closeDistance = float.MaxValue;
            foreach (GameObject player in c.f.playerList)
            {
                float distanceToPlayer = Vector2.Distance(pivotPoint.transform.position, player.transform.position);
                if (distanceToPlayer <= closeDistance)
                {
                    j = player;
                    closeDistance = distanceToPlayer;
                }
            }
        }
        return j;
    }
    public GameObject farthestPlayer(GameObject j)
    {

        if (c.f.playerList.Count != 0)
        {
            float farthestDistance = 0f;
            foreach (GameObject player in c.f.playerList)
            {
                float distanceToPlayer = Vector2.Distance(pivotPoint.transform.position, player.transform.position);
                if (distanceToPlayer >= farthestDistance)
                {
                    j = player;
                    farthestDistance = distanceToPlayer;
                }
            }
        }
        return j;
    }

    public float faceDirChange(Vector2 flatDir)
    {

        flatDir -= new Vector2(pivotPoint.transform.position.x, pivotPoint.transform.position.y);
        float mathDir = Mathf.Atan2(flatDir.x, flatDir.y) * Mathf.Rad2Deg;
        if (mathDir < 0)
        {
            return 360f + mathDir;
        }
        else return mathDir;
    }

}
