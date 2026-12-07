using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;
using System;

public class attackDelegation : NetworkBehaviour
{


    [NonSerialized] public HashSet<GameObject> playerList = new HashSet<GameObject>();

    public GameObject source;

    [SerializeField] public List<attackContext> attackContexts = new List<attackContext>();

    //[SerializeField]public attackContext currentContext;
    public void Start()
    {
        foreach (attackContext i in attackContexts)
        {
            i.f = this;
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
            if (i.isAttacking)
            {
                i.currentTime += Time.deltaTime;
                foreach (attackMod j in i.listOfAttacks)
                {
                    j.onUpdate();
                    if (j.controlPoint.activeSelf) break;
                    i.isAttacking = false;
                }
            }
            else i.currentTime = 0;
        }
    }




}

[Serializable]
public class attackContext
{
    [NonSerialized] public attackDelegation f;
    public float currentTime;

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
            if (!attack.unInterruptable)
            {
                attack.controlPoint.SetActive(false);
            }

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
    public GameObject visMask;
    public GameObject attackProj;
    public GameObject controlPoint;
    public bool unInterruptable;

    [NonSerialized] public attackContext c;
    public float timeBeforeAttack;
    public float timeBeforeTelegraph;
    public float trackingTime;

    public float trackSpeed;
    public Vector2 spawnPoint;
    //public int currentAttackInt;


    public bool spawnAtSourceOrPlayer;
    public Shape attackShape;


    public Target attackTarget;



    public float spreadSpawn;
    public void OnActive()
    {

        
        switch (attackShape)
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
        if(controlPoint == null)return;
        
        
        Vector2 spreadOfSpawn = UnityEngine.Random.insideUnitCircle * spreadSpawn;
        if (spawnAtSourceOrPlayer)
        {
            controlPoint.transform.SetParent(c.f.gameObject.transform);
            controlPoint.transform.localPosition = spawnPoint + spreadOfSpawn;
            controlPoint.transform.localRotation = Quaternion.Euler(0, 0, -faceDirChange(playerFocusChange().transform.position));
        }
        else
        {
            controlPoint.transform.SetParent(null);
            controlPoint.transform.position = spreadOfSpawn;
            controlPoint.transform.position += playerFocusChange().transform.position;
        }
        



    }

    public GameObject playerFocusChange()
    {
        switch (attackTarget)
        {
            case Target.Cycles:
                break;
            case Target.Closest:
                return closestPlayer(playerFocus);
            case Target.Farthest:
                break;
            case Target.Lowest:
                break;
        }
        return playerFocus;
    }



    public void onUpdate()
    {
        playerFocus = playerFocusChange();
        float time = Mathf.Max(0, (c.currentTime - timeBeforeTelegraph) / timeBeforeAttack);
        if (time >= 1)
        {
            controlPoint.gameObject.SetActive(false);
        }
        float scaleX = visMask.transform.localScale.x;
        float scaleY = visMask.transform.localScale.y;
        visMask.transform.localScale = new Vector2(Mathf.Max(scaleX, time), Mathf.Max(scaleY, time));
        visMask.transform.localPosition = new Vector2(0, Mathf.Min(0, -1 + time));
        if(controlPoint == null)return;
        if (time < trackingTime)
        {
            if (attackShape != Shape.Aoe)
            {
                controlPoint.transform.rotation = Quaternion.Lerp(controlPoint.transform.rotation, Quaternion.Euler(0, 0, -faceDirChange(playerFocus.transform.position)), trackSpeed * Time.deltaTime);
            }
            else
            {
                controlPoint.transform.position = Vector2.Lerp(controlPoint.transform.position, playerFocus.transform.position, trackSpeed * Time.deltaTime);
            }
        }

    }
    public void performAttack()
    {
        if (attackShape == Shape.Melee)
        {

            return;
        }
        GameObject g = UnityEngine.GameObject.Instantiate(attackProj, controlPoint.transform.position, controlPoint.transform.rotation);
        ProjectileMovement p = g.GetComponent<ProjectileMovement>();
        p.range = controlPoint.transform.localScale.y;
        //p.source = c.f.source;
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
                float distanceToPlayer = Vector2.Distance(controlPoint.transform.position, player.transform.position);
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
                float distanceToPlayer = Vector2.Distance(controlPoint.transform.position, player.transform.position);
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

        flatDir -= new Vector2(controlPoint.transform.position.x, controlPoint.transform.position.y);
        float mathDir = Mathf.Atan2(flatDir.x, flatDir.y) * Mathf.Rad2Deg;
        if (mathDir < 0)
        {
            return 360f + mathDir;
        }
        else return mathDir;
    }

}
