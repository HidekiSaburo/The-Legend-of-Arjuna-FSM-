using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class QuizManager : MonoBehaviour
{
    public QuizQuestion[] questions;
    public TMP_Text questionText;
    public Button[] optionButtons;
    public TMP_Text feedbackText;

    private int currentQuestionIndex;
    private QuizStateMachine stateMachine;
    public QuizIdleState IdleState;
    public QuizShowQuestionState ShowQuestionState;
    public QuizCheckAnswerState CheckAnswerState;
    public QuizFinishState FinishState;

    private void Awake()
    {
        stateMachine = new QuizStateMachine();
        IdleState = new QuizIdleState(this, stateMachine);
        ShowQuestionState = new QuizShowQuestionState(this, stateMachine);
        CheckAnswerState = new QuizCheckAnswerState(this, stateMachine);
        FinishState = new QuizFinishState(this, stateMachine);
    }

    private void Start()
    {
        stateMachine.Initialize(IdleState);
    }

    private void Update()
    {
        stateMachine.CurrentState.LogicUpdate();
    }

    public void LoadQuestion()
    {
        if (currentQuestionIndex < questions.Length)
        {
            QuizQuestion q = questions[currentQuestionIndex];
            questionText.text = q.question;

            for (int i = 0; i < optionButtons.Length; i++)
            {
                int idx = i;
                optionButtons[i].GetComponentInChildren<TMP_Text>().text = q.options[i];
                optionButtons[i].onClick.RemoveAllListeners();
                optionButtons[i].onClick.AddListener(() => Answer(idx));
            }
        }
        else
        {
            stateMachine.ChangeState(FinishState);
        }
    }

    public void Answer(int index)
    {
        if (index == questions[currentQuestionIndex].correctIndex)
            feedbackText.text = "Benar!";
        else
            feedbackText.text = "Salah!";

        currentQuestionIndex++;
        stateMachine.ChangeState(ShowQuestionState);
    }
}
