using OpenGrind.Core;
using OpenGrind.Session;

namespace OpenGrind.App;

public sealed partial class AppModel
{
    /// Deletes a saved session from disk.
    /// An attempt's help sessions go with it: they have no row of their own, so left behind they would stay hidden, still
    /// counted, and still seed the next help's `earlier`.
    public void DeleteSession(string id)
    {
        var helpIDs = History.FirstOrDefault(e => e.Id == id)?.Practice?.HelpSessions ?? [];
        try
        {
            Store.Delete(id);
        }
        catch (Exception error)
        {
            // It is still on disk: the page stays open and the trail keeps it.
            AppProblem = $"The session couldn't be deleted: {error.Message}";
            return;
        }
        foreach (var helpID in helpIDs)
        {
            try
            {
                Store.Delete(helpID);
            }
            catch (SessionStoreError.NotFound)
            {
                continue;
            }
            catch (Exception error)
            {
                Log.Error($"A help session of the deleted attempt couldn't be deleted: {error.Message}");
                AppProblem = $"The session was deleted, but its help session couldn't be: {error.Message}";
            }
        }
        ForgetReport(id);
        if (HistoryPath.Contains(id)) Back();
        HistoryPath = [.. HistoryPath.Where(open => open != id)];
        _ = ReloadHistory();
    }

    /// Writes the report for a saved session that has none, with the report model in today's settings (`SessionStore.WriteReport`: the call is
    /// added to the saved cost before its answer is read, so a billed report that can't be read is still counted).
    ///
    /// A Learn session gets its summary instead, from the same model (`SessionStore.WriteSummary`).
    public async Task WriteReport(string sessionID)
    {
        // On the plan the report model is the plan's too, asked for now.
        var sessionSettings = await SessionSettings(Settings, forReport: true);
        var generator = sessionSettings.ReportGenerator();
        var store = Store;
        var saved = await Task.Run(() => store.Load(sessionID));
        var learn = saved.Entry.IsLearn;
        IChatModel model;
        if (Options.Demo)
        {
            var input = saved.ReportInput ?? throw new SessionError.NoReportInput();
            model = DemoInterview.Models(input.Config.Dossier, input.Config.Language, learn).Report;
        }
        else
        {
            try
            {
                model = new ChatModelFactory(sessionSettings, Keys, plan: PlanAccess).MakeModel(ModelRole.Report);
            }
            catch (ChatModelFactoryError.MissingAPIKey missing) when (OffersPlan)
            {
                throw new PlanSessionError(new SessionBlocker.MissingAPIKey(missing.Account).MessageOffering(offersPlan: true));
            }
        }
        if (learn) await store.WriteSummary(sessionID, generator, model, sessionSettings.Models.Report);
        else await store.WriteReport(sessionID, generator, model, sessionSettings.Models.Report);
    }

    // From a Learn session to the other kinds

    /// "Practise this" from a Learn session's summary: the start sheet with Practice chosen, in `language`, and the room opens from its starter
    /// code: retrieval from your own memory is the point, so nothing from the Learn session carries over. One Return on the sheet
    ///.
    public void PractiseNow(string problemID, CodeLanguage language)
    {
        if (Practice is not null || (Interview is { } room && room.Result is null) || Entry(problemID) is not { } entry) return;
        LeaveRoomQuietly();
        ShowStartSheet(entry, SessionKind.Practice, new StartPrefill(SessionKind.Practice, language));
    }

    /// "Interview on this": the start sheet with Interview chosen. Not started at once: an interview prepares speech, keys and models first, and
    /// the sheet is where that shows.
    public void InterviewOn(string problemID)
    {
        if (Practice is not null || (Interview is { } room && room.Result is null) || Entry(problemID) is not { } entry) return;
        LeaveRoomQuietly();
        ShowStartSheet(entry, SessionKind.Interview);
    }
}
