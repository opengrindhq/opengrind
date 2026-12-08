namespace OpenGrind.Core.Tests;

/// Stretches of a recorded practice interview (Best Time to Buy and Sell Stock, voice, C++,
/// 30 minutes, Haiku 5.5 talker, Sonnet 5.5 thinker), copied from its events.jsonl.
internal static partial class RecordedInterview1
{
    /// The speech-input events from the candidate's turn after the interviewer's "Okay." (engine
    /// clock 227) to "What do you think?" (clock 246), each with the clock it was logged at. The
    /// phase was approach. The talker answered all three turns with `[WAIT]`, and the next words
    /// were the candidate's "Hello, are you there?" 38 s later.
    public const string WaitedQuestion = """
        {"clock":227.2938,"event":{"speechStarted":{"at":227.127718125}}}
        {"clock":227.8962,"event":{"partial":{"at":227.86234312500002,"text":"this one"}}}
        {"clock":228.3176,"event":{"partial":{"at":228.29171812500002,"text":"this one i think"}}}
        {"clock":228.8098,"event":{"partial":{"at":228.71834312500002,"text":"this one i think i"}}}
        {"clock":228.8962,"event":{"paused":{"at":228.627718125}}}
        {"clock":228.9286,"event":{"turnScore":{"at":228.627718125,"probability":0.013071835041046143}}}
        {"clock":228.9592,"event":{"transcript":{"end":228.627718125,"start":227.127718125,"text":"Just one teacher value."}}}
        {"clock":229.1058,"event":{"partial":{"at":229.062343125,"text":"this one i think i do"}}}
        {"clock":232.5024,"event":{"speechStarted":{"at":232.347718125}}}
        {"clock":233.1273,"event":{"partial":{"at":233.091718125,"text":"and"}}}
        {"clock":233.205,"event":{"partial":{"at":233.17703062500001,"text":"and teach"}}}
        {"clock":233.5059,"event":{"partial":{"at":233.43303062500001,"text":"and teacher"}}}
        {"clock":233.6955,"event":{"paused":{"at":233.38771812500002}}}
        {"clock":233.7051,"event":{"partial":{"at":233.587718125,"text":"and teacher val"}}}
        {"clock":233.7413,"event":{"turnScore":{"at":233.38771812500002,"probability":0.7995262145996094}}}
        {"clock":233.7472,"event":{"transcript":{"end":233.38771812500002,"start":232.347718125,"text":"in teacher value."}}}
        {"clock":233.802,"event":{"resumed":{"at":233.627718125}}}
        {"clock":233.8082,"event":{"partial":{"at":233.777030625,"text":"and teacher value"}}}
        {"clock":234.1962,"event":{"paused":{"at":233.847718125}}}
        {"clock":234.2239,"event":{"turnScore":{"at":233.847718125,"probability":0.08354455232620239}}}
        {"clock":234.2534,"event":{"transcript":{"end":233.847718125,"start":232.347718125,"text":"And teacher value. Yeah."}}}
        {"clock":245.1938,"event":{"speechStarted":{"at":245.066849083}}}
        {"clock":245.7099,"event":{"partial":{"at":245.69084908300002,"text":"what do you"}}}
        {"clock":245.8146,"event":{"partial":{"at":245.776161583,"text":"what do you think"}}}
        {"clock":245.9941,"event":{"paused":{"at":245.706849083}}}
        {"clock":246.0231,"event":{"turnScore":{"at":245.706849083,"probability":0.028926610946655273}}}
        {"clock":246.0561,"event":{"transcript":{"end":245.706849083,"start":245.066849083,"text":"What do you think?"}}}
        {"clock":246.1059,"event":{"turnScore":{"at":245.706849083,"probability":0.5144633054733276}}}
        """;
}

internal static class SpeechInputEventTestExtensions
{
    extension(SpeechInputEvent @event)
    {
        /// The same event `d` seconds later.
        public SpeechInputEvent Shifted(double by) => @event switch
        {
            SpeechInputEvent.SpeechStarted e => e with { At = e.At + by },
            SpeechInputEvent.Partial e => e with { At = e.At + by },
            SpeechInputEvent.Paused e => e with { At = e.At + by },
            SpeechInputEvent.Resumed e => e with { At = e.At + by },
            SpeechInputEvent.TurnScore e => e with { At = e.At + by },
            SpeechInputEvent.Transcript e => e with { Start = e.Start + by, End = e.End + by },
            _ => @event,
        };
    }
}

internal static class RecordedInterview1HarnessExtensions
{
    extension(Harness h)
    {
        /// Sends logged speech-input events at their logged times, shifted so the first arrives
        /// `lead` seconds from now, and waits for the engine to take each one.
        ///
        /// A scripted reply takes no clock time, so before the clock moves on, any committed reply
        /// and its line are left to finish: moving on while one still streams lets the candidate's
        /// next words land before it, which the engine reads as a premature end of turn.
        public async Task ReplaySpeech(string lines, double lead = 1)
        {
            var events = lines.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line =>
            {
                using var doc = System.Text.Json.JsonDocument.Parse(line);
                var clock = doc.RootElement.GetProperty("clock").GetDouble();
                var @event = System.Text.Json.JsonSerializer.Deserialize(doc.RootElement.GetProperty("event"), CoreJson.Default.SpeechInputEvent)!;
                return (Clock: clock, Event: @event);
            }).ToList();
            if (h.Input is not { } input || events.Count == 0) return;
            var offset = h.Clock.Now + lead - events[0].Clock;
            int Taken() => h.Sink.Events.Count(e => e.Kind is SessionEvent.KindType.SpeechInput);
            async Task Settled() => await Fakes.Eventually("the reply settled", async () => await h.Read(e =>
            {
                var committed = e.Run is { } run && !run.Speculative;
                var speaking = e.Utterance is not null;
                return !committed && !speaking;
            }));
            foreach (var line in events)
            {
                var at = line.Clock + offset;
                if (at > h.Clock.Now)
                {
                    await Settled();
                    await h.Advance(at - h.Clock.Now);
                }
                await Settled();
                var before = Taken();
                input.Send(line.Event.Shifted(offset));
                await Fakes.Eventually($"replayed {line.Event}", () => Taken() > before);
            }
        }
    }
}
