using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

public class ChatbotLogic
{
    private readonly Random random;
    private readonly Dictionary<string, List<string>> topicResponses;
    private readonly Dictionary<string, List<string>> topicKeywords;
    private readonly Dictionary<string, Func<string>> responseBuilders;

    private string userName;
    private string favouriteTopic;
    private string lastTopic;
    private string lastSentiment;

    public ChatbotLogic()
    {
        random = new Random();
        userName = "Friend";
        favouriteTopic = string.Empty;
        lastTopic = string.Empty;
        lastSentiment = "Neutral";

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
            ["password"] = new List<string> { "password", "passcode", "login", "mfa", "authentication" },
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
    }

    public ChatbotLogic(UIFormatter formatter) : this()
    {
        _ = formatter;
    }

    public string UserName => userName;

    public string FavouriteTopic => string.IsNullOrWhiteSpace(favouriteTopic) ? "Not set yet" : favouriteTopic;

    public string LastTopic => string.IsNullOrWhiteSpace(lastTopic) ? "No topic yet" : lastTopic;

    public string LastSentiment => lastSentiment;

    public IReadOnlyList<string> Topics => topicResponses.Keys.ToList();

    public ChatbotReply CreateWelcomeReply()
    {
        return new ChatbotReply
        {
            Response = "Welcome to the Cybersecurity Awareness Chatbot. I can help with passwords, phishing, privacy, scams, malware and safe browsing. You can also tell me your name or favourite cybersecurity topic and I will remember it.",
            UserName = UserName,
            FavouriteTopic = FavouriteTopic,
            LastTopic = LastTopic,
            Sentiment = LastSentiment
        };
    }

    public ChatbotReply ProcessUserInput(string userInput)
    {
        if (string.IsNullOrWhiteSpace(userInput))
        {
            return CreateReply("I did not catch anything there. Try asking about passwords, phishing, privacy, scams, malware or safe browsing.");
        }

        string cleanedInput = CleanInput(userInput);
        bool nameUpdated = TryRememberName(userInput);
        string? foundTopic = FindTopic(cleanedInput);
        bool topicUpdated = TryRememberFavouriteTopic(cleanedInput, foundTopic);
        string sentimentIntro = BuildSentimentIntro(cleanedInput);

        if (ShouldExit(cleanedInput))
        {
            return CreateReply($"Thanks for chatting, {userName}. Stay safe online.", true);
        }

        if (IsHelpRequest(cleanedInput))
        {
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

        if (!string.IsNullOrWhiteSpace(foundTopic) && responseBuilders.ContainsKey(foundTopic))
        {
            lastTopic = foundTopic;
            return CreateReply(JoinParts(sentimentIntro, responseBuilders[foundTopic]()));
        }

        if (nameUpdated || topicUpdated)
        {
            string memoryMessage = $"Got it, {userName}. I will remember that your favourite topic is {FavouriteTopic}.";
            if (FavouriteTopic == "Not set yet")
            {
                memoryMessage = $"Got it, {userName}. I will remember your name for the rest of this chat.";
            }

            return CreateReply(JoinParts(sentimentIntro, memoryMessage));
        }

        return CreateReply(JoinParts(sentimentIntro, $"I am not sure I understand yet, {userName}. Try asking about passwords, phishing, privacy, scams, malware or safe browsing."));
    }

    public bool ShouldExit(string input)
    {
        string cleanedInput = CleanInput(input);
        return cleanedInput == "exit" || cleanedInput == "quit" || cleanedInput == "bye" || cleanedInput == "goodbye";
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

    private string GetHelpText(string sentimentIntro)
    {
        string help = "You can ask me about password safety, phishing, privacy, scams, malware and safe browsing. You can also say things like 'tell me more', 'give me another tip', 'my name is Kevin', or 'I am interested in privacy'.";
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
            Sentiment = LastSentiment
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
}
