using System;
using System.IO;
using System.Media;

namespace UNO_ProgrammedInterphase
{
    /// <summary>
    /// Generates clean, subtle in-memory WAV sound effects without needing external audio files.
    /// Toggleable via Settings/Menu.
    /// </summary>
    public static class SoundEffects
    {
        public static bool Enabled { get; set; }

        static SoundEffects()
        {
            Enabled = true;
        }

        public static void PlayCue(string cue)
        {
            if (!Enabled || string.IsNullOrEmpty(cue)) return;

            try
            {
                switch (cue)
                {
                    case "card":
                        PlayNotes(new double[] { 520 }, new int[] { 55 }, 0.18);
                        break;
                    case "action":
                        PlayNotes(new double[] { 587, 784 }, new int[] { 65, 95 }, 0.22);
                        break;
                    case "wild":
                        PlayNotes(new double[] { 523, 659, 784, 1046 }, new int[] { 55, 55, 55, 110 }, 0.22);
                        break;
                    case "uno":
                        PlayNotes(new double[] { 784, 988, 1175 }, new int[] { 75, 75, 160 }, 0.25);
                        break;
                    case "penalty":
                        PlayNotes(new double[] { 330, 240 }, new int[] { 110, 170 }, 0.24);
                        break;
                    case "win":
                        PlayNotes(new double[] { 523, 659, 784, 1046, 1318 }, new int[] { 80, 80, 80, 100, 220 }, 0.25);
                        break;
                }
            }
            catch
            {
                // Ignore audio device errors gracefully so gameplay never interrupts
            }
        }

        private static void PlayNotes(double[] frequencies, int[] durationsMs, double volume)
        {
            const int sampleRate = 22050;
            int totalSamples = 0;
            for (int i = 0; i < durationsMs.Length; i++)
            {
                totalSamples += (int)(sampleRate * (durationsMs[i] / 1000.0));
            }

            byte[] wav = new byte[44 + (totalSamples * 2)];
            using (MemoryStream ms = new MemoryStream(wav))
            using (BinaryWriter bw = new BinaryWriter(ms))
            {
                // RIFF WAV Header (16-bit mono PCM)
                bw.Write(new char[] { 'R', 'I', 'F', 'F' });
                bw.Write(36 + (totalSamples * 2));
                bw.Write(new char[] { 'W', 'A', 'V', 'E' });
                bw.Write(new char[] { 'f', 'm', 't', ' ' });
                bw.Write(16);
                bw.Write((short)1);
                bw.Write((short)1);
                bw.Write(sampleRate);
                bw.Write(sampleRate * 2);
                bw.Write((short)2);
                bw.Write((short)16);
                bw.Write(new char[] { 'd', 'a', 't', 'a' });
                bw.Write(totalSamples * 2);

                for (int n = 0; n < frequencies.Length; n++)
                {
                    int samples = (int)(sampleRate * (durationsMs[n] / 1000.0));
                    double freq = frequencies[n];
                    for (int s = 0; s < samples; s++)
                    {
                        double t = (double)s / sampleRate;
                        // Smooth attack/release envelope to avoid speaker clicks
                        double env = 1.0;
                        if (s < 120) env = s / 120.0;
                        else if (s > samples - 220) env = Math.Max(0.0, (samples - s) / 220.0);

                        double sample = Math.Sin(2.0 * Math.PI * freq * t) * volume * env;
                        short pcm = (short)(sample * short.MaxValue);
                        bw.Write(pcm);
                    }
                }
            }

            MemoryStream playStream = new MemoryStream(wav);
            SoundPlayer player = new SoundPlayer(playStream);
            player.Play();
        }
    }
}
