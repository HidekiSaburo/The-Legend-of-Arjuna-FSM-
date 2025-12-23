using UnityEngine;

public class BossIdleState : BossState
{
    private float idleDuration = 2f;
    private float timer;

    public BossIdleState(RangedBoss boss, BossStateMachine stateMachine) : base(boss, stateMachine) { }

    public override void Enter()
    {
        timer = 0f;
        boss.anim.Play("Idle");
    }

    public override void LogicUpdate()
    {
        timer += Time.deltaTime;
        if (timer >= idleDuration)
        {
            stateMachine.ChangeState(boss.PatrolState);
        }
    }
}