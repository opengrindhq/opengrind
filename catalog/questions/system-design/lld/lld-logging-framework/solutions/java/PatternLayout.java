import java.util.List;
import java.util.Locale;

/** Turns an event into a line by reading its pattern once, left to right. */
class PatternLayout implements Layout {
    static final String DEFAULT = "{time} {level} {logger}: {message}";
    private static final List<String> TOKENS = List.of("{time}", "{level}", "{logger}", "{message}");

    final String pattern;

    PatternLayout(String pattern) {
        this.pattern = pattern;
    }

    @Override
    public String format(LogEvent event) {
        StringBuilder out = new StringBuilder();
        int i = 0;
        while (i < pattern.length()) {
            String token = tokenAt(i);
            if (token != null) {
                out.append(value(token, event));
                i += token.length();
            } else {
                out.append(pattern.charAt(i));
                i++;
            }
        }
        return out.toString();
    }

    private String tokenAt(int i) {
        for (String token : TOKENS) {
            if (pattern.startsWith(token, i)) return token;
        }
        return null;
    }

    private static String value(String token, LogEvent event) {
        switch (token) {
            case "{time}":
                return Long.toString(event.time);
            case "{level}":
                return event.level.toUpperCase(Locale.ROOT);
            case "{logger}":
                return event.logger;
            default:
                return event.message;
        }
    }
}
