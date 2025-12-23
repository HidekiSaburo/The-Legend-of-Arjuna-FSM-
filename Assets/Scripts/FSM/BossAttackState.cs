using UnityEngine;

public class BossAttackState : BossState
{
    public BossAttackState(RangedBoss boss, BossStateMachine stateMachine) : base(boss, stateMachine) { }

    public override void LogicUpdate()
    {
        boss.cooldownTimer += Time.deltaTime;

        // Kalau ultimate → pakai cooldown lebih cepat
        float currentCooldown = boss.isInUltimateMode 
                                ? boss.ultimateAttackCooldown 
                                : boss.attackCooldown;

        if (boss.PlayerInSight())
        {
            if (boss.cooldownTimer >= currentCooldown)
            {
                boss.cooldownTimer = 0;
                boss.anim.SetTrigger("RangedBoss");
            }
        }
        else
        {
            stateMachine.ChangeState(boss.PatrolState);
        }
    }
}
