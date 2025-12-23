public class QuizIdleState : QuizState
{
    public QuizIdleState(QuizManager quiz, QuizStateMachine stateMachine) : base(quiz, stateMachine) { }
    public override void Enter()
    {
        quiz.feedbackText.text = "Klik untuk mulai Quiz!";
    }
}

public class QuizShowQuestionState : QuizState
{
    public QuizShowQuestionState(QuizManager quiz, QuizStateMachine stateMachine) : base(quiz, stateMachine) { }
    public override void Enter()
    {
        quiz.LoadQuestion();
    }
}

public class QuizCheckAnswerState : QuizState
{
    public QuizCheckAnswerState(QuizManager quiz, QuizStateMachine stateMachine) : base(quiz, stateMachine) { }
    public override void Enter()
    {
        // sudah ditangani di QuizManager.Answer()
    }
}

public class QuizFinishState : QuizState
{
    public QuizFinishState(QuizManager quiz, QuizStateMachine stateMachine) : base(quiz, stateMachine) { }
    public override void Enter()
    {
        quiz.feedbackText.text = "Quiz Selesai!";
    }
}
