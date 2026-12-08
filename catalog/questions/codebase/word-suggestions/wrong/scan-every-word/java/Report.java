import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.TreeMap;

/** Text views for the support console. The search box never reads these. */
final class Report {
    static final int WORD_COLUMN = 30;
    private static final int[][] BANDS = {{1, 9}, {10, 99}, {100, 999}, {1_000, 9_999}, {10_000, -1}};

    private Report() {}

    /** One line per row, numbered from 1, the counts lined up on the right. */
    static String table(String title, List<Match> rows) {
        if (rows.isEmpty()) return title + ": nothing to show";
        int width = 1;
        for (Match row : rows) width = Math.max(width, Math.min(WORD_COLUMN, row.word.length()));
        StringBuilder out = new StringBuilder(title).append(':');
        int place = 1;
        for (Match row : rows) {
            out.append('\n').append(String.format("%3d. %-" + width + "s %9d",
                    place++, Words.shorten(row.word, WORD_COLUMN), row.count));
        }
        return out.toString();
    }

    /** How many words fall in each band of counts, so support can see how long the tail is. */
    static String bands(List<Match> matches) {
        int[] tally = new int[BANDS.length];
        for (Match match : matches) {
            for (int i = 0; i < BANDS.length; i++) {
                if (match.count >= BANDS[i][0] && (BANDS[i][1] < 0 || match.count <= BANDS[i][1])) {
                    tally[i]++;
                    break;
                }
            }
        }
        List<String> lines = new ArrayList<>();
        for (int i = 0; i < BANDS.length; i++) {
            String label = BANDS[i][1] < 0 ? BANDS[i][0] + "+" : BANDS[i][0] + "-" + BANDS[i][1];
            lines.add(String.format("%12s searches: %d words", label, tally[i]));
        }
        return String.join("\n", lines);
    }

    /** Words per first character, most first, for watching where the tree grows. */
    static String byFirstCharacter(List<Match> matches) {
        Map<Character, Integer> tally = new TreeMap<>();
        for (Match match : matches) tally.merge(match.word.charAt(0), 1, Integer::sum);
        List<Map.Entry<Character, Integer>> order = new ArrayList<>(tally.entrySet());
        order.sort((a, b) -> !a.getValue().equals(b.getValue())
                ? Integer.compare(b.getValue(), a.getValue()) : Character.compare(a.getKey(), b.getKey()));
        List<String> lines = new ArrayList<>();
        for (Map.Entry<Character, Integer> entry : order) lines.add("'" + entry.getKey() + "': " + entry.getValue());
        return String.join("\n", lines);
    }
}
