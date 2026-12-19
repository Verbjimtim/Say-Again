using System;
using System.Collections.Generic;
using AFVReplay.Audio;

namespace AFVReplay.Tests
{
    /// <summary>Duck Discord.</summary>
    internal static class DuckTests
    {
        private static void Assert(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }

        private sealed class FakeApp : IAppVolume
        {
            public readonly List<string> Calls = new List<string>();
            public float Volume = 1f; // as a fraction of what it was before ducking
            public bool Fail;
            public int Sessions = 1;
            public int Duck(float level)
            {
                Calls.Add("duck " + level.ToString("0.0"));
                if (Fail) throw new InvalidCastException("test");
                if (Sessions > 0) Volume = level;
                return Sessions;
            }
            public void Restore() { Calls.Add("restore"); Volume = 1f; }
            public DiscordState Found = DiscordState.Ready;
            public int Probes;
            public DiscordState Probe() { Probes++; return Found; }
        }

        /// <summary>
        /// Lowers Discord by the chosen % while the radio is busy, holds through short gaps, comes back after the
        /// Resume Media delay (2 s when that is Never), follows a change of amount, does nothing while off,
        /// comes back if switched off mid-call, and comes back on shutdown.
        /// </summary>
        internal static void DiscordDucksWhileRadioBusy()
        {
            var app = new FakeApp();
            var now = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
            bool on = false, busy = false;
            int percent = 50;
            TimeSpan? delay = TimeSpan.FromSeconds(2);
            var d = new DiscordDucker(app, () => on, () => busy, () => percent, () => delay, () => now);
            void Step(double seconds) { for (int i = 0; i < seconds * 10; i++) { now = now.AddMilliseconds(100); d.Tick(); } }

            busy = true; Step(1);
            Assert(app.Calls.Count == 0, "off: Discord left alone");
            busy = false; Step(1);

            on = true; Step(1);
            Assert(app.Calls.Count == 0, "quiet radio: Discord left alone");
            busy = true; Step(0.1);
            Assert(d.Ducked && Math.Abs(app.Volume - 0.5f) < 0.001, "lowered by 50%: " + app.Volume);
            Step(6); // rescans every 5 s
            Assert(app.Calls.Count >= 2 && app.Calls.TrueForAll(c => c == "duck 0.5"), "re-checked for new Discord audio while ducked: " + string.Join(",", app.Calls));
            busy = false; Step(1.5);
            busy = true; Step(1); // readback within the delay
            busy = false; Step(1.5);
            Assert(d.Ducked, "still ducked through short gaps");
            Step(1);
            Assert(!d.Ducked && app.Calls[app.Calls.Count - 1] == "restore" && app.Volume == 1f, "back 2 s after quiet");

            // Changing the amount while ducked applies straight away.
            busy = true; Step(0.2);
            percent = 100; Step(0.1);
            Assert(app.Volume == 0f, "100% = silent, applied while ducked: " + app.Volume);
            percent = 50;

            // Switching off mid-call puts it back.
            on = false; Step(0.1);
            Assert(!d.Ducked && app.Volume == 1f, "switching off mid-call restores");

            // Resume Media "never": comes back after 2 s instead of staying quiet.
            on = true; delay = null;
            busy = true; Step(1);
            busy = false; Step(1.9);
            Assert(d.Ducked, "never: still ducked at 1.9 s");
            Step(0.2);
            Assert(!d.Ducked && app.Volume == 1f, "never: back after 2 s");

            // A 5 s Resume Media delay.
            delay = TimeSpan.FromSeconds(5);
            busy = true; Step(1);
            busy = false; Step(4.5);
            Assert(d.Ducked, "5 s: still ducked at 4.5 s");
            Step(1);
            Assert(!d.Ducked, "5 s: back");

            // Shutdown puts it back (Windows would otherwise remember the lowered volume).
            busy = true; Step(0.2);
            d.Dispose();
            Assert(!d.Ducked && app.Volume == 1f && app.Calls[app.Calls.Count - 1] == "restore", "shutdown restores");
            int n = app.Calls.Count;
            d.Dispose();
            Assert(app.Calls.Count == n, "nothing more after shutdown");
        }

        /// <summary>The Media tab's Discord line: off, not running, no audio yet, ready, ducked now.</summary>
        internal static void DiscordStatusShown()
        {
            var app = new FakeApp();
            var now = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
            bool on = false, busy = false;
            var d = new DiscordDucker(app, () => on, () => busy, () => 50, () => TimeSpan.FromSeconds(2), () => now);
            void Step(double seconds) { for (int i = 0; i < seconds * 10; i++) { now = now.AddMilliseconds(100); d.Tick(); } }

            Step(5);
            Assert(d.State == DiscordState.Off && app.Probes == 0, "off: shows off, never looks for Discord");
            app.Found = DiscordState.NotRunning;
            on = true; Step(0.1);
            Assert(d.State == DiscordState.NotRunning && app.Probes == 1, "switched on: looks straight away");
            Step(5);
            Assert(app.Probes == 3, "then every 2 s: " + app.Probes);
            app.Found = DiscordState.NoAudio; Step(2);
            Assert(d.State == DiscordState.NoAudio, "running, no audio yet");
            app.Found = DiscordState.Ready; Step(2);
            Assert(d.State == DiscordState.Ready, "ready");
            busy = true; Step(0.1);
            Assert(d.State == DiscordState.Lowered, "ducked now");
            int probes = app.Probes;
            Step(3);
            Assert(app.Probes == probes, "no extra looking while ducked");
            busy = false; Step(2.5);
            Assert(!d.Ducked && d.State == DiscordState.Ready, "back to ready after restoring: " + d.State);
            on = false; Step(0.1);
            Assert(d.State == DiscordState.Off, "switched off");
            Assert(UI.SayAgainPage.DuckStatusText(null) == "unavailable" && UI.SayAgainPage.DuckStatusText(DiscordState.Lowered) == "ducked now", "status text");
        }

        /// <summary>
        /// "Ducked now" only when Discord really was lowered: a failed attempt shows "checking..." and a call with
        /// no Discord audio shows "no audio yet". A failing attempt is retried every 5 s, not every 100 ms.
        /// </summary>
        internal static void DuckStatusIsHonest()
        {
            var app = new FakeApp { Fail = true };
            var now = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
            bool busy = false;
            var d = new DiscordDucker(app, () => true, () => busy, () => 50, () => TimeSpan.FromSeconds(2), () => now);
            void Step(double seconds) { for (int i = 0; i < seconds * 10; i++) { now = now.AddMilliseconds(100); d.Tick(); } }

            busy = true; Step(0.1);
            Assert(d.State == DiscordState.Unknown, "failed duck is not 'ducked now': " + d.State);
            Step(3);
            Assert(app.Calls.Count == 1, "no retry every tick: " + app.Calls.Count);
            Step(2.5);
            Assert(app.Calls.Count == 2, "retried after 5 s: " + app.Calls.Count);
            app.Fail = false; Step(5);
            Assert(d.State == DiscordState.Lowered && app.Volume == 0.5f, "works once Windows answers: " + d.State);
            busy = false; Step(2.5);

            app.Sessions = 0; app.Volume = 1f;
            busy = true; Step(0.1);
            Assert(d.State == DiscordState.NoAudio, "no Discord audio to lower: " + d.State);
            app.Sessions = 1; Step(5.1);
            Assert(d.State == DiscordState.Lowered && app.Volume == 0.5f, "Discord audio that starts mid-call is lowered at the next rescan: " + d.State);
            busy = false; Step(2.5);
            Assert(!d.Ducked && app.Volume == 1f, "restored");

            // Amounts that aren't exact as decimals (90% -> 0.1) don't re-apply on every tick.
            foreach (int pct in new[] { 10, 30, 70, 90 })
            {
                var odd = new FakeApp();
                bool b = true;
                var d2 = new DiscordDucker(odd, () => true, () => b, () => pct, () => TimeSpan.FromSeconds(2), () => now);
                for (int i = 0; i < 30; i++) { now = now.AddMilliseconds(100); d2.Tick(); }
                Assert(odd.Calls.Count == 1, $"{pct}%: applied once in 3 s, not every tick: {odd.Calls.Count}");
            }
        }

        internal static void DuckSettings()
        {
            var s = new ReplaySettings();
            Assert(!s.DuckDiscord && s.DuckPercent == 50, "off by default, 50%");
            s.DuckPercent = 0; s.Normalise();
            Assert(s.DuckPercent == 10, "at least 10%");
            s.DuckPercent = 250; s.Normalise();
            Assert(s.DuckPercent == 100, "at most 100%");
            s.DuckPercent = 34; s.Normalise();
            Assert(s.DuckPercent == 30, "in tens: " + s.DuckPercent);

            var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "afvreplay-test-" + Guid.NewGuid() + ".xml");
            try
            {
                new ReplaySettings { DuckDiscord = true, DuckPercent = 70 }.Save(path);
                var loaded = ReplaySettings.Load(path);
                Assert(loaded.DuckDiscord && loaded.DuckPercent == 70, "saved");
            }
            finally { System.IO.File.Delete(path); }
        }

        /// <summary>
        /// A stand-in for the Windows volume mixer: one remembered level per app/device (as Windows keeps), and
        /// streams that open and close. A stream opens at the remembered level.
        /// </summary>
        private sealed class FakeMixer
        {
            public readonly Dictionary<string, float> Remembered = new Dictionary<string, float>();
            public readonly List<Stream> Open = new List<Stream>();

            public sealed class Stream { public string Key; public float Volume; }

            public Stream OpenStream(string key)
            {
                if (!Remembered.TryGetValue(key, out float v)) Remembered[key] = v = 1f;
                var s = new Stream { Key = key, Volume = v };
                Open.Add(s);
                return s;
            }

            public void Set(Stream s, float v) { s.Volume = v; Remembered[s.Key] = v; }

            public List<IAppSession> Sessions()
            {
                var list = new List<IAppSession>();
                foreach (var s in Open) list.Add(new Session(this, s));
                return list;
            }

            private sealed class Session : IAppSession
            {
                private readonly FakeMixer mixer;
                private readonly Stream stream;
                public Session(FakeMixer mixer, Stream stream) { this.mixer = mixer; this.stream = stream; }
                public string Key => stream.Key;
                public bool TryGetVolume(out float level) { level = stream.Volume; return mixer.Open.Contains(stream); }
                public bool SetVolume(float level) { if (!mixer.Open.Contains(stream)) return false; mixer.Set(stream, level); return true; }
                public void Dispose() { }
            }
        }

        /// <summary>
        /// Discord reopens its audio while lowered (Windows starts the new stream at the lowered level): it must not
        /// be lowered again on top, and must still come back, including when it was closed at the moment of putting back.
        /// </summary>
        internal static void DiscordComesBackAfterReopeningItsAudio()
        {
            const string K = "discord|speakers";
            bool Near(float a, float b) => Math.Abs(a - b) < 0.001f;

            // Reopened while lowered, then put back.
            var mixer = new FakeMixer();
            var a = mixer.OpenStream(K);
            mixer.Set(a, 0.8f);
            var app = new WindowsAppVolume(mixer.Sessions);
            Assert(app.Duck(0.2f) == 1 && Near(a.Volume, 0.16f), "lowered to 20%: " + a.Volume);
            mixer.Open.Remove(a);
            var b = mixer.OpenStream(K);
            Assert(Near(b.Volume, 0.16f), "Windows opens it at the lowered level");
            app.Duck(0.2f); // the 5 s rescan
            Assert(Near(b.Volume, 0.16f), "not lowered again on top: " + b.Volume);
            app.Restore();
            Assert(Near(b.Volume, 0.8f) && Near(mixer.Remembered[K], 0.8f), "the reopened stream comes back: " + b.Volume);
            Assert(app.Pending == 0, "nothing left to put back");

            // Closed when putting back, reopened later at the lowered level.
            mixer = new FakeMixer();
            a = mixer.OpenStream(K);
            app = new WindowsAppVolume(mixer.Sessions);
            app.Duck(0.5f);
            mixer.Open.Remove(a);
            app.Restore();
            Assert(app.Pending == 1, "remembered for when it reopens");
            b = mixer.OpenStream(K);
            Assert(Near(b.Volume, 0.5f), "reopens lowered");
            app.Probe();
            Assert(Near(b.Volume, 1f) && app.Pending == 0, "put back when it reopens: " + b.Volume);

            // Reopened after the duck at a level someone else chose: left alone.
            mixer = new FakeMixer();
            a = mixer.OpenStream(K);
            app = new WindowsAppVolume(mixer.Sessions);
            app.Duck(0.5f);
            mixer.Open.Remove(a);
            app.Restore();
            mixer.Remembered[K] = 0.3f;
            b = mixer.OpenStream(K);
            app.Probe();
            Assert(Near(b.Volume, 0.3f) && app.Pending == 0, "a level set by the user is left alone: " + b.Volume);

            // Moved by the user while lowered: lowered from their new level, and back to it.
            mixer = new FakeMixer();
            a = mixer.OpenStream(K);
            app = new WindowsAppVolume(mixer.Sessions);
            app.Duck(0.5f);
            mixer.Set(a, 0.6f);
            app.Duck(0.5f);
            Assert(Near(a.Volume, 0.3f), "lowered from the user's new level: " + a.Volume);
            app.Restore();
            Assert(Near(a.Volume, 0.6f), "back to the user's new level: " + a.Volume);

            // Many ducks with Discord reopening each time: no creeping down.
            mixer = new FakeMixer();
            a = mixer.OpenStream(K);
            app = new WindowsAppVolume(mixer.Sessions);
            for (int i = 0; i < 10; i++)
            {
                app.Duck(0.2f);
                mixer.Open.Clear();
                a = mixer.OpenStream(K);
                app.Duck(0.2f);
                app.Restore();
            }
            Assert(Near(a.Volume, 1f), "full volume after 10 ducks: " + a.Volume);
        }
    }
}
