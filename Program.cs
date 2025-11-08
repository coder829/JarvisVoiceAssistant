using System;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Diagnostics;

namespace JarvisVoiceAssistant
{
    class Program
    {
        static SpeechSynthesizer syn = new SpeechSynthesizer();
        static SpeechRecognitionEngine recognizer = new SpeechRecognitionEngine();

        static void Main(string[]args)
        {
            DateTime now = DateTime.Now;
            int hour = now.Hour;

            if(hour < 12)
            {
                syn.Speak("Good Morning, Kaustav !");
            }
            else if(hour < 18)
            {
                syn.Speak("Good Afternoon, Kaustav !");
            }
            else{
                syn.Speak("Good Evening, Kaustav !");
            }

            syn.Speak("I am Jarvis, your voice assistant. How can I help you?");
            
            recognizer.SetInputToDefaultAudioDevice();

            Choices commands = new Choices();
            commands.Add(new string[] 
            { "hello", "open google", "open youtube", "what time is it", "what is the date", "close" });

            GrammarBuilder gb = new GrammarBuilder();
            gb.Append(commands);

            Grammar g = new Grammar(gb);
            recognizer.LoadGrammar(g);

            recognizer.SpeechRecognized += Recognizer_SpeechRecognized;

            recognizer.RecognizeAsync(RecognizeMode.Multiple);
            
            Console.WriteLine("Jarvis is listening... (say something!)");
            Console.ReadLine();

        }
        static void Recognizer_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {

            string command = e.Result.Text.ToLower();
            Console.WriteLine("You said: " + command);
            switch(command)
            {
                case "hello":
                syn.Speak("Hello Kaustav! How are you?");
                break;

                case "open google":
                syn.Speak("Opening Google...");
                Process.Start(new ProcessStartInfo("https://www.google.com") { UseShellExecute = true });
                break;

                case "open youtube":
                syn.Speak("Opening Youtube...");
                Process.Start(new ProcessStartInfo("https://www.youtube.com") { UseShellExecute = true });
                break;

                case "what time is it":
                string time = DateTime.Now.ToString("h:mm tt");
                syn.Speak("The current time is" + time);
                break;

                case "what is the date":
                string date = DateTime.Now.ToString("dddd, MMMM dd yyyy");
                syn.Speak("Today is" + date);
                break;

                case "close":
                syn.Speak("Goodbye Kaustav. Shutting down.");
                Environment.Exit(0);
                break;

                default:
                syn.Speak("Sorry, I didn't understand that.");
                break;
            }
            Console.WriteLine("Listening...");
        }
    }
}