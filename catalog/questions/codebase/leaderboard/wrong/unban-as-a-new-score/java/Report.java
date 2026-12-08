import java.util.List;

/** Text views of the board for the support console. The game never reads these. */
final class Report {
    private Report() {}

    /** One line per entry, lined up in columns: place, id, score. */
    static String table(List<Entry> entries, int firstPlace) {
        StringBuilder out = new StringBuilder();
        for (int offset = 0; offset < entries.size(); offset++) {
            Entry entry = entries.get(offset);
            if (offset > 0) out.append('\n');
            out.append(String.format("%7d. %-12s %11d", firstPlace + offset, Names.shorten(entry.name, 12), entry.score));
        }
        return out.toString();
    }

    /** A player's latest submissions, newest first, each marked kept or not. */
    static String history(String player, List<SubmissionLog.Submission> submissions) {
        if (submissions.isEmpty()) return player + ": no submissions";
        StringBuilder out = new StringBuilder(player).append(':');
        for (SubmissionLog.Submission submission : submissions) out.append("\n  ").append(submission.describe());
        return out.toString();
    }
}
