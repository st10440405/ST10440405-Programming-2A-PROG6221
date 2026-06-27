# ST10440405 Programming 2A PROG6221

## Cybersecurity Awareness Chatbot Part 3

Student number: ST10440405  
Project name: Cybersecurity Awareness Chatbot  
Module: PROG6221  
Year: 2026

## What This Project Is

This project is the Part 3 version of my Cybersecurity Awareness Chatbot. The program started as a console chatbot and was later developed into a Windows Forms GUI. For Part 3, I added the features that make the chatbot more useful as a small cybersecurity assistant: it can manage tasks and reminders, run a quiz, recognise natural-language style commands, and keep an activity log of important actions.

The chatbot is written in C# using Windows Forms. The main aim is to help a normal user learn and practise safer online habits, especially around passwords, phishing, scams, privacy settings, malware and safe browsing.

## Main Features

* Windows Forms GUI with a chat history, input box, topic buttons and session status panel.
* Voice greeting using the included `greeting.wav` file.
* Cybersecurity-themed visual branding using `ascii_art.png`.
* Keyword recognition for password, phishing, privacy, scam, malware and browsing topics.
* Randomised topic replies so the bot does not always give the same answer.
* Follow-up handling for messages such as `tell me more` and `give me another tip`.
* Memory for the user's name and favourite cybersecurity topic.
* Basic sentiment detection for worried, curious and frustrated messages.
* Task assistant for adding, viewing, updating, completing and deleting cybersecurity tasks.
* Reminder support using phrases such as `tomorrow`, `today`, `next week`, `in 5 days` or `on 2026-07-05`.
* Ten-question cybersecurity quiz with immediate feedback and a final score.
* Activity log that records key actions and shows the most recent actions on request.
* Error handling for blank, unknown or incomplete commands.

## How To Run It

Open the solution file in Visual Studio:

`ST10440405 PROGRAMMING A.sln`

Then run the project called:

`CybersecurityAwarenessBot`

The project can also be built from the terminal with:

`dotnet build CybersecurityAwarenessBot.csproj`

## Example Commands To Try

`My name is Kevin`

`I am interested in privacy`

`I am worried about scams`

`Tell me about phishing`

`Give me another tip`

`Add task to enable two-factor authentication in 5 days`

`Remind me to review privacy settings tomorrow`

`Show tasks`

`Update task 1 to check bank app security next week`

`Complete task 1`

`Delete task 1`

`Start quiz`

`A`

`Show activity log`

`Show full activity log`

`bye`

## Notes On The Logic

The main chatbot behaviour is kept in `ChatbotLogic.cs`. I used dictionaries and lists to keep the topic responses organised. Each topic has a list of possible responses, and the chatbot randomly selects one when the topic is detected. I also used delegate functions so that each topic can call the correct response builder without making one long block of repeated `if` statements.

For the Part 3 task assistant, I created a `CyberTask` class and stored the tasks in a list. Each task has an ID number, title, created date, optional reminder date and completion status. This makes it possible to add tasks, update them, mark them complete and delete them by task number.

The quiz is stored as a list of `QuizQuestion` objects. Each question has options, the correct answer and a short explanation. The chatbot keeps track of the current question, score and last completed score during the session.

The activity log is stored as a list of `ActivityLogEntry` objects. Important actions are added to the log, including task changes, reminders, quiz starts and completions, topic keyword matches, memory updates and activity log views. The normal activity log command only shows the latest 10 entries so that the response stays readable.

## Files Included

* `Program.cs` starts the GUI application.
* `ChatbotForm.cs` builds and controls the Windows Forms interface.
* `ChatbotLogic.cs` contains the chatbot memory, NLP-style keyword recognition, task assistant, quiz and activity log.
* `AudioManager.cs` plays the voice greeting.
* `greeting.wav` is the voice greeting file.
* `ascii_art.png` is the visual version of the old ASCII branding.
* `.github/workflows/dotnet.yml` builds the project automatically on GitHub Actions.

## Presentation Guide

For the Part 3 presentation video, a good order is:

1. Show the GUI opening with the voice greeting and status panel.
2. Demonstrate normal cybersecurity questions and a follow-up question.
3. Show memory by entering a name and favourite topic.
4. Add a task with a reminder, then view and complete the task.
5. Start the quiz and answer a few questions.
6. Type `show activity log` and explain how the log records key actions.
7. Briefly explain the main files and the classes used in `ChatbotLogic.cs`.

This should cover the code structure, logic, techniques used and the main Part 3 requirements.
