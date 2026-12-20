using System;
using System.Collections.Generic;
using Vintagestory.API.Common;

namespace CarryOnLib.Tests.Fakes;

public class TestLogger : ILogger
{
    public List<string> Warnings { get; } = [];
    public List<string> Errors { get; } = [];
    public List<string> Notifications { get; } = [];
    public List<string> Debugs { get; } = [];
    public List<string> VerboseDebugs { get; } = [];
    public List<string> Events { get; } = [];
    public List<string> Audits { get; } = [];
    public List<string> Stories { get; } = [];
    public List<string> Builds { get; } = [];
    public List<string> Chats { get; } = [];

    public bool TraceLog { get; set; }

    public event LogEntryDelegate? EntryAdded;

    public void ClearWatchers() => EntryAdded = null;

    public void Log(EnumLogType logType, string message) => EntryAdded?.Invoke(logType, message, []);
    public void Log(EnumLogType logType, string format, params object[] args) => EntryAdded?.Invoke(logType, format, args);
    public void LogException(EnumLogType logType, Exception ex) => EntryAdded?.Invoke(logType, ex.ToString(), []);

    public void Notification(string message) => Notifications.Add(message);
    public void Notification(string format, params object[] args) => Notifications.Add(args is { Length: > 0 } ? string.Format(format, args) : format);

    public void Warning(string message) => Warnings.Add(message);
    public void Warning(string format, params object[] args) => Warnings.Add(args is { Length: > 0 } ? string.Format(format, args) : format);
    public void Warning(Exception e) => Warnings.Add(e.ToString());

    public void Error(string message) => Errors.Add(message);
    public void Error(string format, params object[] args) => Errors.Add(args is { Length: > 0 } ? string.Format(format, args) : format);
    public void Error(Exception e) => Errors.Add(e.ToString());

    public void Debug(string message) => Debugs.Add(message);
    public void Debug(string format, params object[] args) => Debugs.Add(args is { Length: > 0 } ? string.Format(format, args) : format);

    public void VerboseDebug(string message) => VerboseDebugs.Add(message);
    public void VerboseDebug(string format, params object[] args) => VerboseDebugs.Add(args is { Length: > 0 } ? string.Format(format, args) : format);

    public void Event(string message) => Events.Add(message);
    public void Event(string format, params object[] args) => Events.Add(args is { Length: > 0 } ? string.Format(format, args) : format);

    public void Audit(string message) => Audits.Add(message);
    public void Audit(string format, params object[] args) => Audits.Add(args is { Length: > 0 } ? string.Format(format, args) : format);

    public void StoryEvent(string message) => Stories.Add(message);
    public void StoryEvent(string format, params object[] args) => Stories.Add(args is { Length: > 0 } ? string.Format(format, args) : format);

    public void Build(string message) => Builds.Add(message);
    public void Build(string format, params object[] args) => Builds.Add(args is { Length: > 0 } ? string.Format(format, args) : format);

    public void Chat(string message) => Chats.Add(message);
    public void Chat(string format, params object[] args) => Chats.Add(args is { Length: > 0 } ? string.Format(format, args) : format);

    public void Fatal(string message) => Errors.Add("FATAL: " + message);
    public void Fatal(string format, params object[] args) => Errors.Add("FATAL: " + (args is { Length: > 0 } ? string.Format(format, args) : format));
    public void Fatal(Exception e) => Errors.Add("FATAL: " + e);

    public void Worldgen(string message) { }
    public void Worldgen(string format, params object[] args) { }
}

