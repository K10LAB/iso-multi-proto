using UnityEngine;
using Unity.Netcode;
using UnityEngine.Events;
using Unity.VisualScripting;

using UnityEngine.UI;
using Unity.Jobs;
using UnityEngine.UIElements;

[System.Serializable]
public class attackMod : NetworkBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public attackDelegation.attackContext c;

    public float timeBeforeAttack;
    public float timeBeforeTelegraph;
    public float trackingTime;
    
    public GameObject playerFocus;
    //public GameObject attackProj;

    //[SerializeField] public GameObject visTell;
    public SpriteRenderer visMask;
    public SpriteRenderer visSprite;
    //public Sprite teleSprite;

    //public Vector2 spawnPoint;

    public float trackSpeed;
    
    //public float[] attackIntervals;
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
    public void OnEnable()
    {
        visSprite.enabled = true;
        visMask.enabled = true;
        transform.localRotation = Quaternion.Euler(0, 0, -faceDirChange(playerFocusChange().transform.position));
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
        Vector2 spreadOfSpawn = Random.insideUnitCircle * spreadSpawn;
        if (spawnAtSourceOrPlayer)
        {
            transform.localPosition = spreadOfSpawn;
        }
        else
        {
            transform.position = spreadOfSpawn;
            transform.position += playerFocus.transform.position;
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

   

    public void Update()
    {
        float time = Mathf.Max(0, (c.currentTime-timeBeforeTelegraph)/timeBeforeAttack);
        if (time >= 1)
        {
            gameObject.SetActive(false);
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
                transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, -faceDirChange(playerFocusChange().transform.position)), trackSpeed * Time.deltaTime);
            } else
            {
                transform.position = Vector2.Lerp(transform.position, playerFocusChange().transform.position, trackSpeed * Time.deltaTime);
            }
        }
        
        
        

        





        /*
        if (time < 1)
        {
            if (false)
            {
                if(time<trackingTime){
                    
                } 
                transform.localPosition = transform.localRotation * Vector3.up * (visSprite.transform.localScale.y / 2f);
                visMask.transform.localPosition = new Vector2(0, time-1);
            }
            else
            {
                if(time<trackingTime){
                    transform.position = Vector2.Lerp(transform.position, closestPlayer().transform.position, trackSpeed * Time.deltaTime);
                }
                visMask.transform.localScale = new Vector2(time, time);
            }
        } else
        {
            visSprite.enabled = false;
            visMask.enabled = false;
            //spawnAttack();
        }
        public void spawnAttack()
        {
        if(currentAttackInt == attackIntervals.Length) {
            gameObject.SetActive(false);
            return;
        }
        float time = c.currentTime-timeBeforeAttack;
        for (int i = 0; i<currentAttackInt; i++)
        {
            time -= attackIntervals[currentAttackInt];
        }
        if(time>=attackIntervals[currentAttackInt])
        {
            GameObject g = Instantiate(attackProj, spawnPoint, transform.rotation);
            ProjectileMovement p = g.GetComponent<ProjectileMovement>();
            p.range = transform.localScale.y;
            p.source = c.f.source;
            p.SetProjectileDirection(transform.rotation);
            NetworkObject f = g.GetComponent<NetworkObject>();
            f.Spawn();
            currentAttackInt++;
        }
        }
        */
    }

    public GameObject closestPlayer()
    {
        if(c.f.playerList.Count !=0){
            float closeDistance = float.MaxValue;
            foreach (GameObject player in c.f.playerList)
            {
                float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);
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
        
        flatDir -= new Vector2(transform.position.x, transform.position.y);
        float mathDir = Mathf.Atan2(flatDir.x, flatDir.y) * Mathf.Rad2Deg;
        if (mathDir < 0)
        {
            return 360f + mathDir;
        } else return mathDir;
    }
    
    
    

    
    



    

    
}
