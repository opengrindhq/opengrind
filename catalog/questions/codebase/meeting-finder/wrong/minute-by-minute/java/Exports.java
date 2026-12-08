import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

/** Reading the calendar exports people upload: one busy time to a line. */
final class Exports {
    private static final Pattern DATE = Pattern.compile("\\d{4}-\\d{2}-\\d{2}");

    private Exports() {}

    /**
     * The busy times in an export, as {start, end} pairs of minutes, in the order of the lines.
     *
     * A line is a start, the word "to", an end, and then an optional title:
     *     2026-03-02 10:00 to 2026-03-02 11:00 Design review
     *     2026-03-02 14:00 to 15:30 Interviews
     * An end written without a date is on the start's date. Blank lines, and lines whose first character other than a space is '#', are skipped.
     */
    static List<int[]> readExport(String text) {
        List<int[]> out = new ArrayList<>();
        String[] lines = text.split("\\R", -1);
        for (int number = 1; number <= lines.length; number++) {
            String line = lines[number - 1].strip();
            if (line.isEmpty() || line.startsWith("#")) continue;
            String[] parts = line.split("\\s+");
            if (parts.length < 4 || !parts[2].equals("to")) {
                throw new IllegalArgumentException("line " + number + " is not a busy time: " + line);
            }
            int start = Clock.parseTime(parts[0] + " " + parts[1]);
            int end;
            if (DATE.matcher(parts[3]).matches()) {
                if (parts.length < 5) throw new IllegalArgumentException("line " + number + " has no end time: " + line);
                end = Clock.parseTime(parts[3] + " " + parts[4]);
            } else {
                end = Clock.parseTime(parts[0] + " " + parts[3]);
            }
            out.add(new int[] {start, end});
        }
        return out;
    }
}
