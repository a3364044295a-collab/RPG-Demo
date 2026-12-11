using UnityEngine;

public class Boss_WalkState : BossStateBase
{
    public override void Enter()
    {
        boss.PlayerAnimation("Walk");
        boss.navMeshAgent.enabled = true;
        boss.navMeshAgent.speed = boss.walkSpeed;
    }

    public override void Update()
    {
        float distance = Vector3.Distance(boss.transform.position, boss.targetPlayer.transform.position);

        if (distance <= boss.standAttackRange)
        {
            boss.ChangeState(BossState.Attack);
        }
        else if (distance > boss.walkRange)
        {
            boss.ChangeState(BossState.Run);
        }
        else
        {
            boss.navMeshAgent.SetDestination(boss.targetPlayer.transform.position);
        }
    }

    public override void Exit()
    {
        boss.navMeshAgent.enabled = false;
    }
}
