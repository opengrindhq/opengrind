import java.util.ArrayList;
import java.util.List;

/**
 * Turns the text of one log file into spans.
 *
 * <p>Each line is one span, its fields split by spaces:
 *
 * <pre>trace span parent service start end status</pre>
 *
 * for example
 *
 * <pre>r1 s2 s1 payments 09:30:00.030 09:30:00.075 ok</pre>
 *
 * The parent of a root span is written as "-". The status is "ok" or "error". Blank lines are
 * skipped, and a line may end in \r\n when the log was written on another system.
 */
final class LogReader {
    static final int FIELDS = 7;

    private LogReader() {}

    static final class LogFormatException extends IllegalArgumentException {
        final int number;

        LogFormatException(int number, String line, String problem) {
            super("line " + number + ": " + problem + ": \"" + line + "\"");
            this.number = number;
        }
    }

    /** The spans of one log file, in the order they were written. */
    static List<Span> readSpans(String text) {
        List<Span> spans = new ArrayList<>();
        int number = 0;
        int pos = 0;
        while (true) {
            int cut = text.indexOf('\n', pos);
            if (cut < 0) {
                if (pos >= text.length()) {
                    break;
                }
                cut = text.length();
            }
            number++;
            String line = text.substring(pos, cut).strip();
            pos = cut + 1;
            if (!line.isEmpty()) {
                spans.add(parseLine(line, number));
            }
        }
        return spans;
    }

    static Span parseLine(String line, int number) {
        String[] fields = line.split("\\s+");
        if (fields.length != FIELDS) {
            throw new LogFormatException(number, line, "expected " + FIELDS + " fields, found " + fields.length);
        }
        String status = fields[6];
        if (!status.equals("ok") && !status.equals("error")) {
            throw new LogFormatException(number, line, "unknown status \"" + status + "\"");
        }
        int started;
        int ended;
        try {
            started = TimeFormat.parseTime(fields[4]);
            ended = TimeFormat.parseTime(fields[5]);
        } catch (IllegalArgumentException e) {
            throw new LogFormatException(number, line, e.getMessage());
        }
        return new Span(fields[0], fields[1], fields[2], fields[3], started, ended, status.equals("ok"));
    }
}
