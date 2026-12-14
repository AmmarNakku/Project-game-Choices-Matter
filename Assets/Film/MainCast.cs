using System;
using UnityEngine;

namespace PosJaga
{
    public sealed class MainCast : MonoBehaviour
    {
        public enum Mood { Hangat, Gembira, Lega, Cemas, Penasaran, Tegas }

        [Serializable]
        public class Line
        {
            public string actor;
            [TextArea] public string text;
            public Mood mood;
            public AudioClip clip;
        }

        public AudioSource source;
        public Line[] lines;
        public bool Paused { get; private set; }
        public Line Current { get; private set; }
        public float Openness { get; private set; }
        public float Width { get; private set; }
        readonly float[] samples = new float[1024];

        public Line Find(string words)
        {
            int start = words.IndexOf('“');
            int end = words.IndexOf('”');
            if (start < 0 || end <= start) return null;
            string text = words.Substring(start + 1, end - start - 1);
            return Array.Find(lines, l => l.text == text);
        }

        public string IncludeSpeech(StoryBeat beat, string full, string history, bool result, bool deciding, string extra)
        {
            if (result)
            {
                var response = history.EndsWith("A") ? beat.a : beat.b;
                if (Array.Exists(lines, l => l.actor == "Pos" && l.text == response.action))
                    return "Pos    “" + response.action + "”\n\n" + full;
            }
            if (deciding && extra.Length > 0)
                foreach (string note in extra.Split('\n'))
                    if (Find(note) != null) full += "\n\n" + note;
            return full;
        }

        public void Play(Line line)
        {
            if (line == null || !line.clip) return;
            Current = line;
            source.clip = line.clip;
            source.Play();
        }

        public void Stop()
        {
            source.Stop();
            Current = null;
            Openness = 0;
            Width = 1;
        }

        public void Pause(bool pause)
        {
            Paused = pause;
            if (pause) source.Pause();
            else source.UnPause();
        }

        // Read a short window at the current playback position, including brief silences.
        public void Sample()
        {
            if (Paused || Current == null) return;
            AudioClip clip = source.clip;
            int frame = source.timeSamples;
            if (!source.isPlaying || frame >= clip.samples - samples.Length / clip.channels ||
                !clip.GetData(samples, frame))
            {
                Openness = 0;
                Width = 1;
                return;
            }
            float energy = 0, highs = 0, previous = 0;
            for (int i = 0; i < samples.Length; i += clip.channels)
            {
                float v = samples[i];
                energy += v * v;
                highs += (v - previous) * (v - previous);
                previous = v;
            }
            float rms = Mathf.Sqrt(energy * clip.channels / samples.Length);
            float open = Mathf.Clamp01((rms - .009f) * 7.5f);
            float bright = Mathf.InverseLerp(.035f, .43f, highs / (energy + .0001f));
            float blend = 1 - Mathf.Exp(-Time.unscaledDeltaTime * 36);
            Openness = Mathf.Lerp(Openness, open, blend);
            Width = Mathf.Lerp(Width, Mathf.Lerp(1, Mathf.Lerp(.69f, 1.32f, bright), open), blend);
        }
    }
}
