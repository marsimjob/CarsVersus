using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarShowRace
{

    public static class BeepManager
    {
        private static Thread? engineThread;
        private static bool engineRunning = false;

        /// <summary>
        /// Beep for scroll movement (a quick, high-frequency beep).
        /// </summary>
        public static void BeepScroll()
        {
            // A high pitch, short beep
            // frequency must be between 37 and 32767 Hz
            int freq = 2000;      // high frequency
            int dur = 100;        // 100 ms
            Console.Beep(freq, dur);
        }

        /// <summary>
        /// Beep for selecting / confirming (lower pitch / shorter).
        /// </summary>
        public static void BeepSelect()
        {
            int freq = 1200;
            int dur = 150;
            Console.Beep(freq, dur);
        }

        /// <summary>
        /// Start a looping “engine hum” in background (runs until StopEngine is called).
        /// </summary>
        public static void StartEngineHum()
        {
            if (engineRunning)
                return;

            engineRunning = true;
            engineThread = new Thread(() =>
            {
                while (engineRunning)
                {
                    // hum tone: low frequency, short duration
                    Console.Beep(300, 200);  // 300 Hz, 200 ms
                    Thread.Sleep(50);        // a small gap between beeps
                }
            });
            engineThread.IsBackground = true;
            engineThread.Start();
        }

        /// <summary>
        /// Stop the engine hum.
        /// </summary>
        public static void StopEngineHum()
        {
            engineRunning = false;
            engineThread?.Join(300);  // wait a bit (optional)
        }
        public static void PlayHappyBirthday()
        {
            // Define note frequencies (in Hz)
            int[] melody = {
        264, 264, 297, 264, 352, 330, // "Happy birthday to you"
        264, 264, 297, 264, 392, 352, // "Happy birthday to you"
        264, 264, 523, 440, 352, 330, 297, // "Happy birthday dear [Name]"
        466, 466, 440, 352, 392, 352 // "Happy birthday to you"
    };

            // Define note durations (in milliseconds)
            int[] durations = {
        200, 200, 400, 200, 200, 400,
        200, 200, 400, 200, 200, 400,
        200, 200, 400, 200, 200, 200, 200,
        200, 200, 400, 200, 200, 400
    };

            // Play the melody
            for (int i = 0; i < melody.Length; i++)
            {
                Console.Beep(melody[i], durations[i]);
            }
        }
    }

}
