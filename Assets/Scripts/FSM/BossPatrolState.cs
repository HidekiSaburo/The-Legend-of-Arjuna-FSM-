using UnityEngine;

public class BossPatrolState : BossState
{
    public BossPatrolState(RangedBoss boss, BossStateMachine stateMachine) : base(boss, stateMachine) { }

    public override void Enter()
    {
        boss.enemyPatrol.enabled = true;
    }

    public override void LogicUpdate()
    {
        if (boss.PlayerInSight())
        {
            stateMachine.ChangeState(boss.AttackState);
        }
    }

    public override void Exit()
    {
        boss.enemyPatrol.enabled = false;
    }
}