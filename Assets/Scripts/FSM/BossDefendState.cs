using UnityEngine;

public class BossDefendState : BossState
{
    public BossDefendState(RangedBoss boss, BossStateMachine stateMachine) : base(boss, stateMachine) { }

    public override void Enter()
    {
        float chance = Random.value;
        Debug.Log($"[BossDefendState] Chance roll: {chance}");

        if (chance <= 0.3f)
        {
            Debug.Log("[BossDefendState] Boss is evading!");
            boss.anim.SetTrigger("Evade");
        }
        else
        {
            Debug.Log("[BossDefendState] Boss did NOT evade.");
        }
    }

    public override void LogicUpdate()
    {
        if (boss.bossHealth.currentHealth > 0)
        {
            stateMachine.ChangeState(boss.AttackState);
        }
        else
        {
            stateMachine.ChangeState(boss.DeathState);
        }
    }
}