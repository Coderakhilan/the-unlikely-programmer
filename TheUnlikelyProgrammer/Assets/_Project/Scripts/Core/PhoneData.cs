using System;
using System.Collections.Generic;

namespace Unlikely.Core
{
    /// <summary>
    /// What's on Donnie's phone: message threads (some with a downloadable app attached), and the Log app:
    /// everything said to or by Donnie in play (dialogue, calls, videos, decisions) and each new objective, by floor.
    /// </summary>
    public static class PhoneData
    {
        public sealed class Message
        {
            public string text;
            public bool fromMe;
            public string attachment; // e.g. "manual": downloading it installs the Manual app
        }

        public sealed class Thread
        {
            public string contact;
            public readonly List<Message> messages = new List<Message>();
            public bool unread;
        }

        public sealed class LogEntry
        {
            public string where;     // "Floor 2  ·  Human Resources", "The Server Room"
            public string speaker;   // "" = Donnie thinking; "Objective" = a new objective
            public string text;
        }

        /// <summary>The oldest entries go once the log is this long.</summary>
        public const int LogLimit = 3000;

        public static readonly List<Thread> Threads = new List<Thread>();
        public static readonly List<LogEntry> Log = new List<LogEntry>();

        /// <summary>Where Donnie is right now, for log entries (set by the story; null = no heading).</summary>
        public static Func<string> Where;

        /// <summary>Note a line in the Log app. Repeats of the very last entry are skipped.</summary>
        public static void AddLog(string speaker, string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            string where = Where?.Invoke() ?? "";
            speaker = speaker ?? "";
            if (Log.Count > 0)
            {
                var last = Log[Log.Count - 1];
                if (last.text == text && last.speaker == speaker && last.where == where) return;
            }
            Log.Add(new LogEntry { where = where, speaker = speaker, text = text });
            if (Log.Count > LogLimit) Log.RemoveRange(0, Log.Count - LogLimit);
        }
        public static event Action<Thread> MessageArrived;

        public static bool AnyUnread => Threads.Exists(t => t.unread);

        public static Thread AddMessage(string contact, string text, string attachment = null, bool fromMe = false)
        {
            var t = Threads.Find(x => x.contact == contact);
            if (t == null) { t = new Thread { contact = contact }; Threads.Insert(0, t); }
            else { Threads.Remove(t); Threads.Insert(0, t); }
            t.messages.Add(new Message { text = text, fromMe = fromMe, attachment = attachment });
            if (!fromMe) t.unread = true;
            MessageArrived?.Invoke(t);
            return t;
        }

        public static void Clear()
        {
            Threads.Clear();
            Log.Clear();
        }

        public static void ResetStatic()
        {
            Threads.Clear();
            Log.Clear();
            Where = null;
            MessageArrived = null;
        }
    }
}
