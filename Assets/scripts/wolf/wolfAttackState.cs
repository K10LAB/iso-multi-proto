using UnityEngine;
using System;
using UnityEngine.AI;
using Unity.Services.Multiplayer;
using Unity.VisualScripting;
using System.Linq;
using Unity.Services.Lobbies.Models;
using System.Numerics;
using UnityEngine.UIElements;


public class wolfAttackState : wolfBaseState
{
	public wolfAttackState(wolfStateMachine context, wolfStateMachine.wolfStates state): base(context, state){}
	public float currentAttackTime;
	
	public override void EnterState()
	{
		currentAttackTime = 0;
		slash.performAttack();
	}

	public override void UpdateState()
	{
		if (slash.isAttacking)return;
		currentAttackTime += Time.deltaTime;
		foreach (GameObject proj in slash.listOfAttacks)
		{
			
		}		
	}

	public override wolfStateMachine.wolfStates NextState()
	{
		
		//if(currentAttackTime>=5) return wolfStateMachine.wolfStates.Chase;
		return stateKey;
	}

	public override void ExitState()
	{
		slash.cancelAttack();
	}
}
