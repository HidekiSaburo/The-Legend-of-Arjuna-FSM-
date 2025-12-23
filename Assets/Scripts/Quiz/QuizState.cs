public abstract class QuizState
{
    protected QuizManager quiz;
    protected QuizStateMachine stateMachine;

    public QuizState(QuizManager quiz, QuizStateMachine stateMachine)
    {
        this.quiz = quiz;
        this.stateMachine = stateMachine;
    }

    public virtual void Enter() { }
    public virtual void LogicUpdate() { }
    public virtual void Exit() { }
}

public class QuizStateMachine
{
    public QuizState CurrentState { get; private set; }

    public void Initialize(QuizState startState)
    {
        CurrentState = startState;
        startState.Enter();
    }

    public void ChangeState(QuizState newState)
    {
        CurrentState.Exit();
        CurrentState = newState;
        newState.Enter();
    }
}
