using UnityEngine;

public class BossDeathState : BossState
{
    public BossDeathState(RangedBoss boss, BossStateMachine stateMachine) : base(boss, stateMachine) { }

    public override void Enter()
    {
        boss.anim.SetTrigger("Die");
        boss.enabled = false; // disable boss logic
    }
}