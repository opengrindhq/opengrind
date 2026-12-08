import java.util.Locale;
import java.util.regex.Pattern;

/**
 * Which words the service takes, and how what people type is matched against them.
 *
 * <p>Words come from the search box as people typed them. The service keeps one spelling of each, in
 * lower case, so the box always shows the same word however it was first typed.
 */
final class Words {
    static final int MAX_LENGTH = 40;

    private static final Pattern WORD = Pattern.compile("[A-Za-z0-9][A-Za-z0-9 -]*");
    private static final Pattern TYPED = Pattern.compile("[A-Za-z0-9 -]*");

    private Words() {}

    /** The word as the service keeps it, or null when text is not a word the service takes. */
    static String clean(String text) {
        if (text == null || text.length() > MAX_LENGTH) return null;
        if (!WORD.matcher(text).matches()) return null;
        return text.toLowerCase(Locale.ROOT);
    }

    /** What has been typed so far, ready to compare with kept words, or null when nothing can match it. */
    static String cleanPrefix(String text) {
        if (text == null || text.length() > MAX_LENGTH) return null;
        if (!TYPED.matcher(text).matches()) return null;
        return text.toLowerCase(Locale.ROOT);
    }

    /** The word cut to fit a column of the support console. */
    static String shorten(String word, int width) {
        if (word.length() <= width) return word;
        return word.substring(0, width - 1) + "~";
    }
}
