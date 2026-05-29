# ST10440405 Programming 2A PROG6221

## Cybersecurity Awareness Chatbot Part 2

Student number: ST10440405  
Project name: Cybersecurity Awareness Chatbot  
Module: PROG6221  
Year: 2026

## What this project is

This is the Part 2 version of my cybersecurity chatbot. Part 1 was a console chatbot, but this version has been changed into a Windows Forms GUI application. The user can type messages into the chat window, click topic buttons, listen to the voice greeting and see the chatbot remember some details during the conversation.

The chatbot focuses on basic cyber safety topics that normal users in South Africa could run into, like weak passwords, phishing, online scams, privacy settings, malware and safe browsing.

## Main features

* GUI interface using Windows Forms
* Voice greeting using the included `greeting.wav` file
* Cybersecurity themed visual branding in the main window
* Keyword recognition for password, phishing, privacy, scam, malware and browsing topics
* Random responses so the same topic does not always give the exact same answer
* Follow up handling for messages like `tell me more` and `give me another tip`
* Memory for the user name and favourite cybersecurity topic
* Sentiment detection for worried, curious and frustrated messages
* Error handling for blank or unknown input
* Code organised with classes, methods, dictionaries, lists and delegates

## How to run it

Open the solution file in Visual Studio:

`ST10440405 PROGRAMMING A.sln`

Then run the project called:

`CybersecurityAwarenessBot`

The project can also be built from the terminal with:

`dotnet build CybersecurityAwarenessBot.csproj`

## Example things to ask

`My name is Kevin`

`I am interested in privacy`

`I am worried about scams`

`Tell me about passwords`

`Give me another tip`

`Explain more`

`What can I ask you about`

`bye`

## Notes on the logic

I used dictionaries and lists to keep the responses organised. Each topic has a list of possible responses, then the chatbot randomly picks one when that topic is detected. I also used a dictionary of delegate functions so that each topic can call the correct response builder without putting everything inside one massive if statement.

The memory is simple, but it works for this assignment. If the user says something like `my name is Kevin`, the bot stores the name. If the user says `I am interested in privacy`, the bot stores privacy as the favourite topic and uses that later when answering.

Sentiment detection is also basic on purpose. It checks for words like worried, scared, frustrated, confused, curious and interested, then changes the tone of the reply before giving the actual cyber safety tip.

## Files included

* `Program.cs` starts the GUI application
* `ChatbotForm.cs` builds and controls the Windows Forms interface
* `ChatbotLogic.cs` contains the chatbot memory, keyword logic, random responses and sentiment checks
* `AudioManager.cs` plays the voice greeting
* `greeting.wav` is the voice greeting file
* `ascii_art.png` is the visual version of the old ASCII branding

## Presentation reminder

For ARC submission, the brief also asks for an unlisted YouTube video. The video should show the GUI running and explain the code structure, the logic, the response handling and the techniques used.
