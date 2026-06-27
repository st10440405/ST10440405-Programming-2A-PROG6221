using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

public class ChatbotLogic
{
    private const int ActivityPreviewLimit = 10;

    private readonly Random random;
    private readonly Dictionary<string, List<string>> topicResponses;
    private readonly Dictionary<string, List<string>> topicKeywords;
    private readonly Dictionary<string, Func<string>> responseBuilders;
    private readonly List<CyberTask> tasks;
    private readonly List<ActivityLogEntry> activityLog;
    private readonly List<QuizQuestion> quizQuestions;

    private string userName;
    private string favouriteTopic;
    private string lastTopic;
    private string lastSentiment;
    private int nextTaskId;
    private int currentQuizQuestionIndex;
    private int quizScore;
    private int lastQuizScore;
    private int lastQuizTotal;
    private bool quizInProgress;

    public ChatbotLogic()
    {
        random = new Random();
        userName = "Friend";
        favouriteTopic = string.Empty;
        lastTopic = string.Empty;
        lastSentiment = "Neutral";
        nextTaskId = 1;
        currentQuizQuestionIndex = 0;
        quizScore = 0;
        lastQuizScore = -1;
        lastQuizTotal = 0;
        quizInProgress = false;
        tasks = new List<CyberTask>();
        activityLog = new List<ActivityLogEntry>();

        topicResponses = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
        {
            ["password"] = new List<string>
            {
                "use a long password that mixes words, numbers and symbols. Try not to reuse it on different accounts.",
                "a password manager can help you create strong passwords and remember them safely.",
                "turn on multi factor authentication wherever it is available, because a password alone is not enough anymore."
            },
            ["phishing"] = new List<string>
            {
                "slow down before clicking links in emails or SMS messages. Check the sender, the spelling, and the real web address first.",
                "banks and trusted companies should not ask for your password by email. Go straight to the official website instead.",
                "watch out for messages that rush you. Scammers often use fear to make people click before thinking."
            },
            ["privacy"] = new List<string>
            {
                "review the privacy settings on your social media accounts so strangers cannot see more than they need to.",
                "only share personal information when there is a real reason. Your ID number, address and banking details should be protected.",
                "app permissions matter. If a flashlight app wants your contacts or location, that is a warning sign."
            },
            ["scam"] = new List<string>
            {
                "if a deal looks too good to be true, pause and verify it before sending money or personal information.",
                "never pay an unknown person just because they are pressuring you. Scammers rely on panic and urgency.",
                "for South African users, it helps to check suspicious banking messages directly through your bank app or official call centre."
            },
            ["malware"] = new List<string>
            {
                "avoid downloading apps or files from unknown websites. Stick to trusted stores and official sources.",
                "keep your antivirus and operating system updated so known threats are blocked before they cause trouble.",
                "do not open unexpected attachments, even if they look like invoices or delivery notes."
            },
            ["browsing"] = new List<string>
            {
                "look for HTTPS before entering private details on a website. The lock icon is not perfect, but it is still a useful first check.",
                "be careful on public WiFi. Avoid banking or sensitive work unless you trust the network or use a VPN.",
                "keep your browser updated and remove extensions you do not use anymore."
            }
        };

        topicKeywords = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
        {
            ["password"] = new List<string> { "password", "passcode", "login", "mfa", "authentication", "two factor", "2fa" },
            ["phishing"] = new List<string> { "phishing", "email", "link", "fake message", "suspicious message" },
            ["privacy"] = new List<string> { "privacy", "private", "personal information", "data", "permissions" },
            ["scam"] = new List<string> { "scam", "scammer", "fraud", "too good", "bank message" },
            ["malware"] = new List<string> { "malware", "virus", "trojan", "download", "attachment" },
            ["browsing"] = new List<string> { "browsing", "browser", "wifi", "website", "https", "vpn" }
        };

        responseBuilders = new Dictionary<string, Func<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (string topic in topicResponses.Keys)
        {
            string savedTopic = topic;
            responseBuilders[savedTopic] = () => BuildTopicResponse(savedTopic);
        }

        quizQuestions = BuildQuizQuestions();
        AddActivity("Chatbot session started.");
    }

    public string UserName => userName;

    public string FavouriteTopic => string.IsNullOrWhiteSpace(favouriteTopic) ? "Not set yet" : favouriteTopic;

    public string LastTopic => string.IsNullOrWhiteSpace(lastTopic) ? "No topic yet" : lastTopic;

    public string LastSentiment => lastSentiment;

    public int ActiveTaskCount => tasks.Count(task => !task.IsCompleted);

    public int ActivityLogCount => activityLog.Count;

    public string QuizStatus
    {
        get
        {
            if (quizInProgress)
            {
                return $"Question {currentQuizQuestionIndex + 1}/{quizQuestions.Count}, score {quizScore}";
            }

            if (lastQuizScore >= 0)
            {
                return $"Last score {lastQuizScore}/{lastQuizTotal}";
            }

            return "Not started";
        }
    }

    public IReadOnlyList<string> Topics => topicResponses.Keys.ToList();

    public ChatbotReply CreateWelcomeReply()
    {
        return new ChatbotReply
        {
            Response = "Welcome to the Cybersecurity Awareness Chatbot. I can help with passwords, phishing, privacy, scams, malware and safe browsing. For Part 3, you can also add cybersecurity tasks, set reminders, start a quiz and ask to see the activity log.",
            UserName = UserName,
            FavouriteTopic = FavouriteTopic,
            LastTopic = LastTopic,
            Sentiment = LastSentiment,
            ActiveTaskCount = ActiveTaskCount,
            QuizStatus = QuizStatus,
            ActivityLogCount = ActivityLogCount
        };
    }

    public ChatbotReply ProcessUserInput(string userInput)
    {
        if (string.IsNullOrWhiteSpace(userInput))
        {
            return CreateReply("I did not catch anything there. Try asking about passwords, phishing, privacy, scams, malware, safe browsing, tasks, reminders, the quiz or the activity log.");
        }

        string cleanedInput = CleanInput(userInput);
        string sentimentIntro = BuildSentimentIntro(cleanedInput);

        if (ShouldExit(cleanedInput))
        {
            AddActivity("Chatbot session ended by the user.");
            return CreateReply($"Thanks for chatting, {userName}. Stay safe online.", true);
        }

        if (quizInProgress)
        {
            if (IsActivityLogRequest(cleanedInput))
            {
                return HandleActivityLogRequest(cleanedInput, sentimentIntro);
            }

            if (IsTaskListRequest(cleanedInput))
            {
                AddActivity("Task list viewed while quiz was in progress.");
                return CreateReply(JoinParts(sentimentIntro, BuildTaskList()));
            }

            if (IsQuizStopRequest(cleanedInput))
            {
                AddActivity($"Quiz cancelled after {currentQuizQuestionIndex} question(s) answered.");
                quizInProgress = false;
                return CreateReply(JoinParts(sentimentIntro, "Quiz stopped. You can start again by typing 'start quiz'."));
            }

            if (!IsStartQuizRequest(cleanedInput))
            {
                return ProcessQuizAnswer(cleanedInput, sentimentIntro);
            }
        }

        if (IsActivityLogRequest(cleanedInput))
        {
            return HandleActivityLogRequest(cleanedInput, sentimentIntro);
        }

        if (IsTaskListRequest(cleanedInput))
        {
            AddActivity("Task list viewed.");
            return CreateReply(JoinParts(sentimentIntro, BuildTaskList()));
        }

        ChatbotReply? taskReply = TryProcessTaskCommand(userInput, cleanedInput, sentimentIntro);
        if (taskReply != null)
        {
            return taskReply;
        }

        if (IsStartQuizRequest(cleanedInput))
        {
            return StartQuiz(sentimentIntro);
        }

        bool nameUpdated = TryRememberName(userInput);
        string? foundTopic = FindTopic(cleanedInput);
        bool topicUpdated = TryRememberFavouriteTopic(cleanedInput, foundTopic);

        if (IsHelpRequest(cleanedInput))
        {
            AddActivity("Help command recognised through keyword detection.");
            return CreateReply(GetHelpText(sentimentIntro));
        }

        if (IsGreeting(cleanedInput))
        {
            return CreateReply(JoinParts(sentimentIntro, $"Hi {userName}. What cybersecurity topic do you want to look at today?"));
        }

        if (cleanedInput.Contains("how are you"))
        {
            return CreateReply(JoinParts(sentimentIntro, $"I am running well, {userName}. I am ready to help you stay safer online."));
        }

        if (cleanedInput.Contains("purpose") || cleanedInput.Contains("why are you here"))
        {
            return CreateReply(JoinParts(sentimentIntro, "My purpose is to teach practical cybersecurity habits in a simple way, especially for everyday online risks like scams, phishing and weak passwords."));
        }

        if (IsFollowUp(cleanedInput) && string.IsNullOrWhiteSpace(foundTopic) && !string.IsNullOrWhiteSpace(lastTopic))
        {
            foundTopic = lastTopic;
        }

        if (nameUpdated || topicUpdated)
        {
            if (nameUpdated)
            {
                AddActivity($"NLP memory updated: user name saved as {userName}.");
            }

            if (topicUpdated)
            {
                AddActivity($"NLP memory updated: favourite topic saved as {FavouriteTopic}.");
            }

            string memoryMessage = $"Got it, {userName}. I will remember that your favourite topic is {FavouriteTopic}.";
            if (FavouriteTopic == "Not set yet")
            {
                memoryMessage = $"Got it, {userName}. I will remember your name for the rest of this chat.";
            }

            return CreateReply(JoinParts(sentimentIntro, memoryMessage));
        }

        if (!string.IsNullOrWhiteSpace(foundTopic) && responseBuilders.ContainsKey(foundTopic))
        {
            lastTopic = foundTopic;
            AddActivity($"NLP keyword match: responded to the {foundTopic} topic.");
            return CreateReply(JoinParts(sentimentIntro, responseBuilders[foundTopic]()));
        }

        return CreateReply(JoinParts(sentimentIntro, $"I am not sure I understand yet, {userName}. Try asking about passwords, phishing, privacy, scams, malware, safe browsing, tasks, reminders, the quiz or the activity log."));
    }

    public bool ShouldExit(string input)
    {
        string cleanedInput = CleanInput(input);
        return cleanedInput == "exit" || cleanedInput == "quit" || cleanedInput == "bye" || cleanedInput == "goodbye";
    }

    private ChatbotReply HandleActivityLogRequest(string cleanedInput, string sentimentIntro)
    {
        bool showAll = IsFullActivityLogRequest(cleanedInput);
        AddActivity(showAll ? "Full activity log viewed." : "Activity log viewed.");
        return CreateReply(JoinParts(sentimentIntro, BuildActivityLog(showAll)));
    }

    private ChatbotReply? TryProcessTaskCommand(string originalInput, string cleanedInput, string sentimentIntro)
    {
        ChatbotReply? completionReply = TryCompleteTaskCommand(cleanedInput, sentimentIntro);
        if (completionReply != null)
        {
            return completionReply;
        }

        ChatbotReply? deleteReply = TryDeleteTaskCommand(cleanedInput, sentimentIntro);
        if (deleteReply != null)
        {
            return deleteReply;
        }

        ChatbotReply? updateReply = TryUpdateTaskCommand(originalInput, cleanedInput, sentimentIntro);
        if (updateReply != null)
        {
            return updateReply;
        }

        ChatbotReply? reminderReply = TrySetReminderForExistingTaskCommand(originalInput, cleanedInput, sentimentIntro);
        if (reminderReply != null)
        {
            return reminderReply;
        }

        return TryCreateTaskCommand(originalInput, cleanedInput, sentimentIntro);
    }

    private ChatbotReply? TryCreateTaskCommand(string originalInput, string cleanedInput, string sentimentIntro)
    {
        bool reminderIntent = Regex.IsMatch(cleanedInput, @"\b(remind me to|set a reminder to|set reminder to)\b", RegexOptions.IgnoreCase);
        bool taskIntent = Regex.IsMatch(cleanedInput, @"\b(add|create|new)\b.*\btask\b", RegexOptions.IgnoreCase);

        if (!reminderIntent && !taskIntent)
        {
            return null;
        }

        string title = ExtractTaskTitle(originalInput, reminderIntent);
        if (string.IsNullOrWhiteSpace(title))
        {
            return CreateReply(JoinParts(sentimentIntro, "Please tell me what task to add. For example: add task to enable two-factor authentication in 5 days."));
        }

        DateTime? reminderDate = ExtractReminderDate(ref title, out string reminderText);
        title = NormaliseTaskTitle(title);

        if (string.IsNullOrWhiteSpace(title))
        {
            return CreateReply(JoinParts(sentimentIntro, "Please give the task a clear description, such as 'review privacy settings'."));
        }

        var task = new CyberTask
        {
            Id = nextTaskId,
            Title = title,
            CreatedAt = DateTime.Now,
            ReminderDate = reminderDate
        };
        nextTaskId++;
        tasks.Add(task);

        string reminderSentence = string.Empty;
        if (reminderDate.HasValue)
        {
            reminderSentence = $" Reminder set for {reminderDate.Value:dd MMM yyyy}.";
            AddActivity($"Task added: '{title}' (reminder set for {reminderDate.Value:dd MMM yyyy}).");
        }
        else
        {
            AddActivity($"Task added: '{title}'.");
            if (reminderIntent)
            {
                reminderSentence = " I added the task, but I could not find a reminder date. Try words like 'tomorrow' or 'in 5 days'.";
            }
        }

        AddActivity($"NLP command recognised: task/reminder request for '{title}'.");
        string response = $"Task {task.Id} added: '{task.Title}'.{reminderSentence}";
        return CreateReply(JoinParts(sentimentIntro, response));
    }

    private ChatbotReply? TryCompleteTaskCommand(string cleanedInput, string sentimentIntro)
    {
        Match match = Regex.Match(cleanedInput, @"\b(?:complete|finish|done|mark)\s+task\s+#?(\d+)\b|\btask\s+#?(\d+)\s+(?:complete|done|completed)\b", RegexOptions.IgnoreCase);
        if (!match.Success)
        {
            return null;
        }

        int taskId = GetMatchedTaskId(match);
        CyberTask? task = FindTaskById(taskId);
        if (task == null)
        {
            return CreateReply(JoinParts(sentimentIntro, $"I could not find task {taskId}. Type 'show tasks' to see the current list."));
        }

        if (task.IsCompleted)
        {
            return CreateReply(JoinParts(sentimentIntro, $"Task {task.Id} is already marked as complete: '{task.Title}'."));
        }

        task.IsCompleted = true;
        task.CompletedAt = DateTime.Now;
        AddActivity($"Task completed: '{task.Title}'.");
        return CreateReply(JoinParts(sentimentIntro, $"Nice, task {task.Id} is now complete: '{task.Title}'."));
    }

    private ChatbotReply? TryDeleteTaskCommand(string cleanedInput, string sentimentIntro)
    {
        Match match = Regex.Match(cleanedInput, @"\b(?:delete|remove)\s+task\s+#?(\d+)\b", RegexOptions.IgnoreCase);
        if (!match.Success)
        {
            return null;
        }

        int taskId = GetMatchedTaskId(match);
        CyberTask? task = FindTaskById(taskId);
        if (task == null)
        {
            return CreateReply(JoinParts(sentimentIntro, $"I could not find task {taskId}. Type 'show tasks' to see the current list."));
        }

        tasks.Remove(task);
        AddActivity($"Task deleted: '{task.Title}'.");
        return CreateReply(JoinParts(sentimentIntro, $"Task {task.Id} deleted: '{task.Title}'."));
    }

    private ChatbotReply? TryUpdateTaskCommand(string originalInput, string cleanedInput, string sentimentIntro)
    {
        Match match = Regex.Match(originalInput, @"\b(?:update|rename|change)\s+task\s+#?(\d+)\s+(?:to|as)\s+(.+)", RegexOptions.IgnoreCase);
        if (!match.Success)
        {
            return null;
        }

        int taskId = GetMatchedTaskId(match);
        CyberTask? task = FindTaskById(taskId);
        if (task == null)
        {
            return CreateReply(JoinParts(sentimentIntro, $"I could not find task {taskId}. Type 'show tasks' to see the current list."));
        }

        string newTitle = match.Groups[2].Value;
        DateTime? reminderDate = ExtractReminderDate(ref newTitle, out string reminderText);
        newTitle = NormaliseTaskTitle(newTitle);
        if (string.IsNullOrWhiteSpace(newTitle))
        {
            return CreateReply(JoinParts(sentimentIntro, "Please give the updated task a clear description."));
        }

        string oldTitle = task.Title;
        task.Title = newTitle;
        if (reminderDate.HasValue)
        {
            task.ReminderDate = reminderDate;
        }

        string reminderSentence = reminderDate.HasValue ? $" Reminder updated to {reminderDate.Value:dd MMM yyyy}." : string.Empty;
        AddActivity($"Task updated: '{oldTitle}' changed to '{task.Title}'.");
        return CreateReply(JoinParts(sentimentIntro, $"Task {task.Id} updated to: '{task.Title}'.{reminderSentence}"));
    }

    private ChatbotReply? TrySetReminderForExistingTaskCommand(string originalInput, string cleanedInput, string sentimentIntro)
    {
        Match match = Regex.Match(originalInput, @"\bset(?: a)? reminder\s+for\s+task\s+#?(\d+)\s*(.*)", RegexOptions.IgnoreCase);
        if (!match.Success)
        {
            return null;
        }

        int taskId = GetMatchedTaskId(match);
        CyberTask? task = FindTaskById(taskId);
        if (task == null)
        {
            return CreateReply(JoinParts(sentimentIntro, $"I could not find task {taskId}. Type 'show tasks' to see the current list."));
        }

        string reminderText = match.Groups[2].Value;
        DateTime? reminderDate = ExtractReminderDate(ref reminderText, out string reminderDescription);
        if (!reminderDate.HasValue)
        {
            return CreateReply(JoinParts(sentimentIntro, $"Please include a reminder date for task {task.Id}, for example: set reminder for task {task.Id} in 3 days."));
        }

        task.ReminderDate = reminderDate;
        AddActivity($"Reminder set for task '{task.Title}' on {reminderDate.Value:dd MMM yyyy}.");
        return CreateReply(JoinParts(sentimentIntro, $"Reminder set for task {task.Id}: '{task.Title}' on {reminderDate.Value:dd MMM yyyy}."));
    }

    private ChatbotReply StartQuiz(string sentimentIntro)
    {
        if (quizInProgress)
        {
            return CreateReply(JoinParts(sentimentIntro, "A quiz is already in progress. Answer with A, B, C or D, or type 'stop quiz'."));
        }

        quizInProgress = true;
        currentQuizQuestionIndex = 0;
        quizScore = 0;
        AddActivity("Cybersecurity quiz started.");

        return CreateReply(JoinParts(sentimentIntro, "Cybersecurity quiz started. Answer each question with A, B, C or D.", BuildCurrentQuizQuestion()));
    }

    private ChatbotReply ProcessQuizAnswer(string cleanedInput, string sentimentIntro)
    {
        int? selectedAnswer = GetQuizAnswerIndex(cleanedInput);
        if (!selectedAnswer.HasValue)
        {
            return CreateReply(JoinParts(sentimentIntro, "Please answer the quiz question with A, B, C or D.", BuildCurrentQuizQuestion()));
        }

        QuizQuestion question = quizQuestions[currentQuizQuestionIndex];
        bool isCorrect = selectedAnswer.Value == question.CorrectOptionIndex;
        if (isCorrect)
        {
            quizScore++;
        }

        string correctLetter = ((char)('A' + question.CorrectOptionIndex)).ToString();
        string feedback = isCorrect
            ? $"Correct. {question.Explanation}"
            : $"Not quite. The correct answer is {correctLetter}. {question.Explanation}";

        currentQuizQuestionIndex++;
        if (currentQuizQuestionIndex >= quizQuestions.Count)
        {
            quizInProgress = false;
            lastQuizScore = quizScore;
            lastQuizTotal = quizQuestions.Count;
            string finalFeedback = BuildQuizFinalFeedback();
            AddActivity($"Cybersecurity quiz completed with a score of {quizScore}/{quizQuestions.Count}.");
            return CreateReply(JoinParts(sentimentIntro, feedback, finalFeedback));
        }

        return CreateReply(JoinParts(sentimentIntro, feedback, BuildCurrentQuizQuestion()));
    }

    private string BuildTopicResponse(string topic)
    {
        List<string> responses = topicResponses[topic];
        string selectedResponse = responses[random.Next(responses.Count)];

        if (string.Equals(favouriteTopic, topic, StringComparison.OrdinalIgnoreCase))
        {
            return $"Since you are interested in {topic}, {selectedResponse}";
        }

        if (!string.Equals(userName, "Friend", StringComparison.OrdinalIgnoreCase))
        {
            return $"{userName}, {selectedResponse}";
        }

        return selectedResponse;
    }

    private string? FindTopic(string cleanedInput)
    {
        foreach (KeyValuePair<string, List<string>> topicEntry in topicKeywords)
        {
            if (topicEntry.Value.Any(cleanedInput.Contains))
            {
                return topicEntry.Key;
            }
        }

        return null;
    }

    private bool TryRememberName(string originalInput)
    {
        Match match = Regex.Match(originalInput, @"\b(my name is|call me|i am|i'm)\s+([A-Za-z ]{2,30})", RegexOptions.IgnoreCase);
        if (!match.Success)
        {
            return false;
        }

        string possibleName = match.Groups[2].Value.Trim();
        if (ContainsAny(CleanInput(possibleName), new[] { "worried", "curious", "frustrated", "scared", "confused", "interested" }))
        {
            return false;
        }

        userName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(possibleName.ToLowerInvariant());
        return true;
    }

    private bool TryRememberFavouriteTopic(string cleanedInput, string? foundTopic)
    {
        bool memoryPhraseFound = ContainsAny(cleanedInput, new[]
        {
            "interested in",
            "favourite topic",
            "favorite topic",
            "i like",
            "i care about"
        });

        if (memoryPhraseFound && !string.IsNullOrWhiteSpace(foundTopic))
        {
            favouriteTopic = foundTopic;
            return true;
        }

        return false;
    }

    private string BuildSentimentIntro(string cleanedInput)
    {
        if (ContainsAny(cleanedInput, new[] { "worried", "scared", "anxious", "nervous", "overwhelmed", "unsafe" }))
        {
            lastSentiment = "Worried";
            return "I get why that can feel stressful. We can take it one step at a time.";
        }

        if (ContainsAny(cleanedInput, new[] { "frustrated", "annoyed", "confused", "stuck", "angry" }))
        {
            lastSentiment = "Frustrated";
            return "No stress. Cybersecurity can feel confusing at first, so I will keep it simple.";
        }

        if (ContainsAny(cleanedInput, new[] { "curious", "interested", "wondering", "tell me" }))
        {
            lastSentiment = "Curious";
            return "Nice, curiosity is a good way to learn this stuff properly.";
        }

        lastSentiment = "Neutral";
        return string.Empty;
    }

    private string BuildTaskList()
    {
        if (tasks.Count == 0)
        {
            return "You do not have any cybersecurity tasks yet. Try: add task to enable two-factor authentication in 5 days.";
        }

        var builder = new StringBuilder();
        builder.AppendLine("Here are your current cybersecurity tasks:");

        foreach (CyberTask task in tasks.OrderBy(task => task.IsCompleted).ThenBy(task => task.Id))
        {
            string status = task.IsCompleted ? "Complete" : "Open";
            string reminder = task.ReminderDate.HasValue ? $" Reminder: {task.ReminderDate.Value:dd MMM yyyy}." : string.Empty;
            builder.AppendLine($"{task.Id}. [{status}] {task.Title}.{reminder}");
        }

        return builder.ToString().TrimEnd();
    }

    private string BuildActivityLog(bool showAll)
    {
        if (activityLog.Count == 0)
        {
            return "No activity has been recorded yet.";
        }

        List<ActivityLogEntry> selectedEntries = showAll
            ? activityLog.ToList()
            : activityLog.Skip(Math.Max(0, activityLog.Count - ActivityPreviewLimit)).ToList();

        var builder = new StringBuilder();
        builder.AppendLine(showAll ? "Here is the full activity log:" : "Here is a summary of recent actions:");

        for (int i = 0; i < selectedEntries.Count; i++)
        {
            ActivityLogEntry entry = selectedEntries[i];
            builder.AppendLine($"{i + 1}. [{entry.Timestamp:dd MMM HH:mm}] {entry.Description}");
        }

        if (!showAll && activityLog.Count > ActivityPreviewLimit)
        {
            builder.AppendLine("Type 'show full activity log' to view the full history.");
        }

        return builder.ToString().TrimEnd();
    }

    private string BuildCurrentQuizQuestion()
    {
        QuizQuestion question = quizQuestions[currentQuizQuestionIndex];
        var builder = new StringBuilder();
        builder.AppendLine($"Question {currentQuizQuestionIndex + 1} of {quizQuestions.Count}: {question.Prompt}");

        for (int i = 0; i < question.Options.Count; i++)
        {
            char optionLabel = (char)('A' + i);
            builder.AppendLine($"{optionLabel}. {question.Options[i]}");
        }

        return builder.ToString().TrimEnd();
    }

    private string BuildQuizFinalFeedback()
    {
        double percentage = quizQuestions.Count == 0 ? 0 : (double)quizScore / quizQuestions.Count;
        string comment;

        if (percentage >= 0.8)
        {
            comment = "Excellent work. You have a strong understanding of everyday cybersecurity habits.";
        }
        else if (percentage >= 0.5)
        {
            comment = "Good effort. A little more practice with phishing, passwords and privacy will make the ideas stronger.";
        }
        else
        {
            comment = "Keep practising. The goal is not only the score, but learning safer online habits step by step.";
        }

        return $"Quiz complete. Your score is {quizScore}/{quizQuestions.Count}. {comment}";
    }

    private void AddActivity(string description)
    {
        activityLog.Add(new ActivityLogEntry
        {
            Timestamp = DateTime.Now,
            Description = description
        });
    }

    private CyberTask? FindTaskById(int taskId)
    {
        return tasks.FirstOrDefault(task => task.Id == taskId);
    }

    private static List<QuizQuestion> BuildQuizQuestions()
    {
        return new List<QuizQuestion>
        {
            new QuizQuestion(
                "What is the safest way to handle a suspicious link in an email?",
                new[] { "Click it quickly before it expires", "Open it in a private browser", "Check the sender and go to the official website yourself", "Forward it to all contacts" },
                2,
                "It is safer to verify the sender and visit the official website directly instead of trusting the link."),
            new QuizQuestion(
                "Which password habit is the strongest?",
                new[] { "Using one password everywhere", "Using a long unique password for each account", "Using your birthday", "Sharing passwords with trusted friends" },
                1,
                "Long unique passwords reduce the damage if one website is breached."),
            new QuizQuestion(
                "What does multi factor authentication add to an account?",
                new[] { "A second proof of identity", "A shorter password", "Automatic public sharing", "A way to skip updates" },
                0,
                "Multi factor authentication adds another verification step, such as an app code or approval prompt."),
            new QuizQuestion(
                "Why should app permissions be reviewed?",
                new[] { "Apps should always access everything", "Permissions do not affect privacy", "Some apps ask for more access than they need", "It makes the phone slower on purpose" },
                2,
                "Limiting permissions helps protect private information like contacts, location and photos."),
            new QuizQuestion(
                "What is a common sign of a phishing message?",
                new[] { "Calm wording and no request", "Urgent pressure to click or share details", "A message from a verified app store", "A normal receipt you expected" },
                1,
                "Phishing often uses fear or urgency to make people act before checking properly."),
            new QuizQuestion(
                "What should you do before downloading software?",
                new[] { "Use official or trusted sources", "Disable antivirus", "Download the first advert result", "Ignore all warnings" },
                0,
                "Official sources lower the risk of malware or modified files."),
            new QuizQuestion(
                "Why are software updates important?",
                new[] { "They only change colours", "They can fix security weaknesses", "They make passwords public", "They remove backups automatically" },
                1,
                "Updates often patch known security problems that attackers could exploit."),
            new QuizQuestion(
                "What is safer on public WiFi?",
                new[] { "Doing sensitive banking on any open network", "Avoiding sensitive tasks or using a trusted VPN", "Turning off screen lock", "Sharing the hotspot password online" },
                1,
                "Public WiFi can be risky, so sensitive work should wait or use trusted protection."),
            new QuizQuestion(
                "Which information should be protected carefully?",
                new[] { "ID numbers and banking details", "A public weather forecast", "A school timetable with no names", "A general cybersecurity tip" },
                0,
                "Identity and banking information can be abused for fraud."),
            new QuizQuestion(
                "What is a good response to an online deal that seems too good to be true?",
                new[] { "Pay immediately", "Share your banking PIN", "Pause and verify it first", "Ignore all reviews" },
                2,
                "Scams often use unrealistic offers, so checking first is the safer choice.")
        };
    }

    private static string ExtractTaskTitle(string input, bool reminderIntent)
    {
        List<string> patterns = reminderIntent
            ? new List<string>
            {
                @"\bremind me to\s+(.+)",
                @"\bset(?: a)? reminder to\s+(.+)"
            }
            : new List<string>
            {
                @"\b(?:add|create)\s+(?:a\s+)?task\s*(?::|-)?\s*(?:to|for|about|called|named)?\s*(.+)",
                @"\bnew task\s*(?::|-)?\s*(?:to|for|about|called|named)?\s*(.+)"
            };

        foreach (string pattern in patterns)
        {
            Match match = Regex.Match(input, pattern, RegexOptions.IgnoreCase);
            if (match.Success)
            {
                return match.Groups[1].Value.Trim();
            }
        }

        return string.Empty;
    }

    private static DateTime? ExtractReminderDate(ref string title, out string reminderText)
    {
        DateTime today = DateTime.Today;
        reminderText = string.Empty;

        Match daysMatch = Regex.Match(title, @"\bin\s+(\d{1,2})\s+days?\b", RegexOptions.IgnoreCase);
        if (daysMatch.Success && int.TryParse(daysMatch.Groups[1].Value, out int days))
        {
            DateTime date = today.AddDays(days);
            RemoveMatchedText(ref title, daysMatch);
            reminderText = $"in {days} day(s)";
            return date;
        }

        Match tomorrowMatch = Regex.Match(title, @"\btomorrow\b", RegexOptions.IgnoreCase);
        if (tomorrowMatch.Success)
        {
            DateTime date = today.AddDays(1);
            RemoveMatchedText(ref title, tomorrowMatch);
            reminderText = "tomorrow";
            return date;
        }

        Match todayMatch = Regex.Match(title, @"\btoday\b", RegexOptions.IgnoreCase);
        if (todayMatch.Success)
        {
            RemoveMatchedText(ref title, todayMatch);
            reminderText = "today";
            return today;
        }

        Match nextWeekMatch = Regex.Match(title, @"\bnext week\b", RegexOptions.IgnoreCase);
        if (nextWeekMatch.Success)
        {
            DateTime date = today.AddDays(7);
            RemoveMatchedText(ref title, nextWeekMatch);
            reminderText = "next week";
            return date;
        }

        Match explicitDateMatch = Regex.Match(title, @"\bon\s+([A-Za-z]+\s+\d{1,2}(?:,\s*\d{4})?|\d{1,2}\s+[A-Za-z]+(?:\s+\d{4})?|\d{1,2}[/-]\d{1,2}[/-]\d{2,4}|\d{4}-\d{1,2}-\d{1,2})\b", RegexOptions.IgnoreCase);
        if (explicitDateMatch.Success)
        {
            string dateText = explicitDateMatch.Groups[1].Value.Trim();
            if (DateTime.TryParse(dateText, CultureInfo.CurrentCulture, DateTimeStyles.None, out DateTime parsedDate)
                || DateTime.TryParse(dateText, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
            {
                RemoveMatchedText(ref title, explicitDateMatch);
                reminderText = $"on {parsedDate:dd MMM yyyy}";
                return parsedDate.Date;
            }
        }

        return null;
    }

    private static void RemoveMatchedText(ref string text, Match match)
    {
        text = text.Remove(match.Index, match.Length).Trim();
        text = Regex.Replace(text, @"\s+", " ");
        text = Regex.Replace(text, @"\b(on|for|at)\s*$", string.Empty, RegexOptions.IgnoreCase).Trim();
    }

    private static string NormaliseTaskTitle(string title)
    {
        string cleanedTitle = Regex.Replace(title.Trim(), @"\s+", " ");
        cleanedTitle = Regex.Replace(cleanedTitle, @"^(to|that i|for me to)\s+", string.Empty, RegexOptions.IgnoreCase);
        cleanedTitle = cleanedTitle.Trim(' ', '.', ',', ';', ':', '!', '?');

        if (string.IsNullOrWhiteSpace(cleanedTitle))
        {
            return string.Empty;
        }

        return char.ToUpperInvariant(cleanedTitle[0]) + cleanedTitle.Substring(1);
    }

    private static int GetMatchedTaskId(Match match)
    {
        foreach (Group group in match.Groups.Cast<Group>().Skip(1))
        {
            if (group.Success && int.TryParse(group.Value, out int taskId))
            {
                return taskId;
            }
        }

        return -1;
    }

    private int? GetQuizAnswerIndex(string cleanedInput)
    {
        Match optionMatch = Regex.Match(cleanedInput, @"\b([a-d])\b", RegexOptions.IgnoreCase);
        if (optionMatch.Success)
        {
            return optionMatch.Groups[1].Value[0] - 'a';
        }

        QuizQuestion question = quizQuestions[currentQuizQuestionIndex];
        for (int i = 0; i < question.Options.Count; i++)
        {
            if (cleanedInput.Contains(CleanInput(question.Options[i])))
            {
                return i;
            }
        }

        return null;
    }

    private static bool IsFollowUp(string cleanedInput)
    {
        return ContainsAny(cleanedInput, new[]
        {
            "another tip",
            "one more",
            "tell me more",
            "explain more",
            "more detail",
            "give me another",
            "continue"
        });
    }

    private static bool IsHelpRequest(string cleanedInput)
    {
        return cleanedInput == "help" || cleanedInput.Contains("what can i ask") || cleanedInput.Contains("what can you do");
    }

    private static bool IsGreeting(string cleanedInput)
    {
        return cleanedInput == "hi" || cleanedInput == "hello" || cleanedInput == "hey";
    }

    private static bool IsTaskListRequest(string cleanedInput)
    {
        return ContainsAny(cleanedInput, new[] { "show tasks", "view tasks", "task list", "my tasks", "show reminders", "view reminders" });
    }

    private static bool IsStartQuizRequest(string cleanedInput)
    {
        return ContainsAny(cleanedInput, new[] { "start quiz", "begin quiz", "take quiz", "cybersecurity quiz", "quiz me" });
    }

    private static bool IsQuizStopRequest(string cleanedInput)
    {
        return ContainsAny(cleanedInput, new[] { "stop quiz", "quit quiz", "cancel quiz", "end quiz" });
    }

    private static bool IsActivityLogRequest(string cleanedInput)
    {
        return ContainsAny(cleanedInput, new[] { "activity log", "show log", "view log", "recent actions", "what have you done", "actions log" });
    }

    private static bool IsFullActivityLogRequest(string cleanedInput)
    {
        return ContainsAny(cleanedInput, new[] { "full activity log", "all activity", "show more activity", "complete activity log" });
    }

    private string GetHelpText(string sentimentIntro)
    {
        string help = "You can ask me about password safety, phishing, privacy, scams, malware and safe browsing. You can also say: 'add task to enable two-factor authentication in 5 days', 'show tasks', 'complete task 1', 'start quiz', 'show activity log', 'my name is Kevin', or 'I am interested in privacy'.";
        return JoinParts(sentimentIntro, help);
    }

    private ChatbotReply CreateReply(string response, bool shouldClose = false)
    {
        return new ChatbotReply
        {
            Response = response,
            ShouldClose = shouldClose,
            UserName = UserName,
            FavouriteTopic = FavouriteTopic,
            LastTopic = LastTopic,
            Sentiment = LastSentiment,
            ActiveTaskCount = ActiveTaskCount,
            QuizStatus = QuizStatus,
            ActivityLogCount = ActivityLogCount
        };
    }

    private static string CleanInput(string input)
    {
        string lower = input.ToLowerInvariant().Trim();
        return Regex.Replace(lower, @"\s+", " ");
    }

    private static bool ContainsAny(string input, IEnumerable<string> values)
    {
        return values.Any(input.Contains);
    }

    private static string JoinParts(params string[] parts)
    {
        return string.Join(Environment.NewLine + Environment.NewLine, parts.Where(part => !string.IsNullOrWhiteSpace(part)));
    }
}

public class ChatbotReply
{
    public string Response { get; set; } = string.Empty;

    public bool ShouldClose { get; set; }

    public string UserName { get; set; } = "Friend";

    public string FavouriteTopic { get; set; } = "Not set yet";

    public string LastTopic { get; set; } = "No topic yet";

    public string Sentiment { get; set; } = "Neutral";

    public int ActiveTaskCount { get; set; }

    public string QuizStatus { get; set; } = "Not started";

    public int ActivityLogCount { get; set; }
}

public class CyberTask
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? ReminderDate { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime? CompletedAt { get; set; }
}

public class ActivityLogEntry
{
    public DateTime Timestamp { get; set; }

    public string Description { get; set; } = string.Empty;
}

public class QuizQuestion
{
    public QuizQuestion(string prompt, IEnumerable<string> options, int correctOptionIndex, string explanation)
    {
        Prompt = prompt;
        Options = options.ToList();
        CorrectOptionIndex = correctOptionIndex;
        Explanation = explanation;
    }

    public string Prompt { get; }

    public List<string> Options { get; }

    public int CorrectOptionIndex { get; }

    public string Explanation { get; }
}
