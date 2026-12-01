using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum Phase
{
    Idle,               // not playing (menu)
    PlayerAsk,          // your turn: ask in the chat OR make a guess
    PlayerGuess,        // you pressed "Make a guess": pick a card
    AnsweringPlayer,    // the AI is answering your question
    PlayerEliminate,    // flip cards down, then press "End turn"
    AITurn,             // the AI is thinking
    AIWaitingForAnswer, // the AI asked you something: press Yes / No
    GameOver
}

// Rules + turn order for the local game against the AI. No networking.
public class GameManager : MonoBehaviour
{
    [Header("Systems")]
    [SerializeField] private BoardManager board;
    [SerializeField] private ChatManager chat;

    [Header("Your secret character")]
    [SerializeField] private TMP_Text secretNameText;
    [SerializeField] private Image secretPortrait;

    [Header("UI")]
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Button guessButton;
    [SerializeField] private TMP_Text guessButtonLabel;
    [SerializeField] private Button endTurnButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private GameObject answerPanel; // holds the Yes / No buttons
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    [Header("AI")]
    [SerializeField] private string aiName = "The Spectre";
    [SerializeField] private float aiThinkTime = 1.5f;
    [SerializeField, Range(0f, 1f)] private float aiRiskyGuessChance = 0.3f;

    private static readonly string[] YesLines =
        { "Yes... the spirits confirm it.", "Yes.", "Indeed, it is so.", "Yes, mortal." };
    private static readonly string[] NoLines =
        { "No... the shadows deny it.", "No.", "Not at all.", "No, mortal." };

    private CharacterData mySecret;      // the character the AI must find
    private AIOpponent ai;
    private Question pendingAIQuestion;  // the question the AI is waiting for you to answer
    private Phase phase = Phase.Idle;

    private void Start()
    {
        board.OnCardClicked += HandleCardClicked;
        chat.OnPlayerMessage += HandlePlayerMessage;

        guessButton.onClick.AddListener(ToggleGuessMode);
        endTurnButton.onClick.AddListener(EndPlayerTurn);
        restartButton.onClick.AddListener(StartNewGame);
        yesButton.onClick.AddListener(() => AnswerAI(true));
        noButton.onClick.AddListener(() => AnswerAI(false));

        answerPanel.SetActive(false);
        endTurnButton.gameObject.SetActive(false);
    }

    // ---------------------------------------------------------------- game flow

    public void StartNewGame()
    {
        StopAllCoroutines();

        board.BuildBoard();
        chat.Clear();

        IReadOnlyList<CharacterData> list = board.Characters;
        mySecret = list[Random.Range(0, list.Count)];
        ai = new AIOpponent(list);

        secretNameText.text = mySecret.characterName;
        secretPortrait.sprite = mySecret.portrait;

        AudioManager.Play(Sfx.Whoosh);
        chat.AddSystem($"{aiName} has picked a secret character. You go first!");
        EnterPlayerAsk();
    }

    // Called by the menu when you leave the game
    public void StopGame()
    {
        StopAllCoroutines();
        phase = Phase.Idle;
    }

    private void EnterPlayerAsk()
    {
        phase = Phase.PlayerAsk;
        answerPanel.SetActive(false);
        endTurnButton.gameObject.SetActive(false);
        guessButton.interactable = true;
        guessButtonLabel.text = "Make a guess";
        chat.SetInputEnabled(true, "Ask a yes/no question...");
        SetStatus("Your turn! Ask a question in the chat, or make a guess.");
    }

    private void EnterPlayerEliminate()
    {
        phase = Phase.PlayerEliminate;
        guessButton.interactable = false;
        endTurnButton.gameObject.SetActive(true);
        chat.SetInputEnabled(false, "Banish cards, then end your turn");
        SetStatus("Banish the cards that don't match, then press End turn.");
    }

    private void EndPlayerTurn()
    {
        if (phase != Phase.PlayerEliminate) return;
        endTurnButton.gameObject.SetActive(false);
        StartCoroutine(AITurnRoutine());
    }

    private void ToggleGuessMode()
    {
        if (phase == Phase.PlayerAsk)
        {
            phase = Phase.PlayerGuess;
            guessButtonLabel.text = "Cancel guess";
            chat.SetInputEnabled(false, "Pick a card to guess...");
            SetStatus("Click the character you think it is... (a wrong guess means you lose!)");
        }
        else if (phase == Phase.PlayerGuess)
        {
            EnterPlayerAsk();
        }
    }

    private void EndGame(bool playerWon, string message)
    {
        phase = Phase.GameOver;
        answerPanel.SetActive(false);
        endTurnButton.gameObject.SetActive(false);
        guessButton.interactable = false;
        chat.SetInputEnabled(false, "Game over");
        chat.AddSystem(message);
        SetStatus(playerWon ? "You win! The spirits are impressed." : "You lose... the spirits cackle.");
        AudioManager.Play(playerWon ? Sfx.Correct : Sfx.Wrong);
    }

    // ---------------------------------------------------------------- player actions

    private void HandleCardClicked(CharacterCard card)
    {
        switch (phase)
        {
            case Phase.PlayerGuess:
                bool correct = card.Data == ai.Secret;
                if (!correct) card.ShowWrongMark();
                chat.AddPlayer($"My guess: {card.Data.characterName}!");
                EndGame(correct, correct
                    ? $"You found it! {ai.Secret.characterName} was the secret."
                    : $"Wrong! {aiName}'s character was {ai.Secret.characterName}.");
                break;

            case Phase.PlayerAsk:
            case Phase.AnsweringPlayer:
            case Phase.PlayerEliminate:
            case Phase.AITurn:
            case Phase.AIWaitingForAnswer:
                card.ToggleEliminated(); // you can flip cards any time while the game runs
                AudioManager.Play(card.IsEliminated ? Sfx.Eliminate : Sfx.Click);
                break;
        }
    }

    // The player typed something in the chat
    private void HandlePlayerMessage(string text)
    {
        if (phase != Phase.PlayerAsk) return;

        List<Question> matches = QuestionBank.FindQuestions(text);

        if (matches.Count == 1)
        {
            StartCoroutine(AnswerPlayerQuestion(matches[0]));
        }
        else if (matches.Count > 1)
        {
            chat.AddAI(aiName, "One question at a time, mortal.");
        }
        else if (QuestionBank.MentionsCharacter(text, board.Characters))
        {
            chat.AddAI(aiName, "To name a character, press \"Make a guess\" and click its card. Careful: a wrong guess means you lose!");
        }
        else
        {
            chat.AddAI(aiName, "I don't understand... Try asking: " + QuestionBank.GetExamples(3));
        }
    }

    private IEnumerator AnswerPlayerQuestion(Question question)
    {
        phase = Phase.AnsweringPlayer;
        guessButton.interactable = false;
        chat.SetInputEnabled(false, "...");
        SetStatus($"{aiName} is considering...");

        yield return new WaitForSeconds(aiThinkTime * 0.6f);

        bool answer = ai.Secret.HasTrait(question.trait);
        chat.AddAI(aiName, Pick(answer ? YesLines : NoLines));

        EnterPlayerEliminate();
    }

    // ---------------------------------------------------------------- AI turn

    private IEnumerator AITurnRoutine()
    {
        phase = Phase.AITurn;
        SetStatus($"{aiName} is thinking...");
        chat.SetInputEnabled(false, "Wait for your turn...");

        yield return new WaitForSeconds(aiThinkTime);

        AIAction action = ai.Decide(aiRiskyGuessChance, out Question question, out CharacterData guess);

        if (action == AIAction.Guess)
        {
            yield return AIGuessRoutine(guess);
            yield break;
        }

        pendingAIQuestion = question;
        chat.AddAI(aiName, question.aiText);
        phase = Phase.AIWaitingForAnswer;
        answerPanel.SetActive(true);
        SetStatus("Answer honestly: Yes or No?");
    }

    private IEnumerator AIGuessRoutine(CharacterData guess)
    {
        chat.AddAI(aiName, $"I think I know... is your character <b>{guess.characterName}</b>?");
        SetStatus($"{aiName} is making a guess...");

        yield return new WaitForSeconds(1.5f);

        if (guess == mySecret)
            EndGame(false, $"{aiName} found your character: {mySecret.characterName}.");
        else
            EndGame(true, $"{aiName} guessed wrong! Your character was {mySecret.characterName}.");
    }

    // The player pressed Yes or No
    private void AnswerAI(bool playerSaidYes)
    {
        if (phase != Phase.AIWaitingForAnswer) return;

        bool truth = mySecret.HasTrait(pendingAIQuestion.trait);
        chat.AddPlayer(playerSaidYes ? "Yes." : "No.");

        if (playerSaidYes != truth)
            chat.AddSystem($"The spirits don't tolerate lies. Your answer was corrected to: {(truth ? "Yes" : "No")}.");

        ai.ProcessAnswer(pendingAIQuestion.trait, truth);
        EnterPlayerAsk();
    }

    // ---------------------------------------------------------------- helpers

    private void SetStatus(string text) => statusText.text = text;

    private static string Pick(string[] lines) => lines[Random.Range(0, lines.Length)];
}