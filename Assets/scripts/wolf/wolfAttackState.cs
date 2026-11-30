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

	
	public override void EnterState()
	{
		attackD.Attack(0);
	}

	public override void UpdateState()
	{
		
		if (!attackD.isAttackActive(0))
		{
			
		}
		
		faceDirChange(closestPlayer().transform.position);
		
	}

	public override wolfStateMachine.wolfStates NextState()
	{
		
		if(attackD.AttackRange(0) < distCheck() && !attackD.isAttackActive(0)) return wolfStateMachine.wolfStates.Chase;
		return stateKey;
	}

	public override void ExitState()
	{
		attackD.Cancel(0);
	}
}
