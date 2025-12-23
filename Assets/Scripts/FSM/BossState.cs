using UnityEngine;

public abstract class BossState
{
    protected RangedBoss boss;
    protected BossStateMachine stateMachine;

    public BossState(RangedBoss boss, BossStateMachine stateMachine)
    {
        this.boss = boss;
        this.stateMachine = stateMachine;
    }

    public virtual void Enter() { }
    public virtual void HandleInput() { }
    public virtual void LogicUpdate() { }
    public virtual void PhysicsUpdate() { }
    public virtual void Exit() { }
}
