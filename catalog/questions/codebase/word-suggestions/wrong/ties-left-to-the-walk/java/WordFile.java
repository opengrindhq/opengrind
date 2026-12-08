import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

/**
 * The nightly word file: every word and its count, so a restarted service starts where it left off.
 *
 * <p>One word per line, its count first and a tab between them. Lines that start with # are notes, and
 * blank lines are skipped.
 *
 * <pre>
 * # words 2
 * 30	rainbow
 * 12	rain
 * </pre>
 */
final class WordFile {
    static final class WordFileException extends IllegalArgumentException {
        final int line;

        WordFileException(int line, String reason) {
            super("line " + line + ": " + reason);
            this.line = line;
        }
    }

    private WordFile() {}

    /** The words and counts in a word file, in file order. Throws WordFileException on a damaged line. */
    static List<Match> read(String text) {
        List<Match> pairs = new ArrayList<>();
        Set<String> seen = new HashSet<>();
        String[] lines = text.split("\n", -1);
        for (int i = 0; i < lines.length; i++) {
            int number = i + 1;
            String line = lines[i].endsWith("\r") ? lines[i].substring(0, lines[i].length() - 1) : lines[i];
            if (line.isEmpty() || line.startsWith("#")) continue;
            int tab = line.indexOf('\t');
            if (tab < 0) throw new WordFileException(number, "no tab between the count and the word");
            String countText = line.substring(0, tab);
            int count = 0;
            if (!countText.isEmpty() && countText.chars().allMatch(c -> c >= '0' && c <= '9')) {
                try {
                    count = Integer.parseInt(countText);
                } catch (NumberFormatException tooLong) {
                    count = 0;
                }
            }
            if (count == 0) throw new WordFileException(number, "bad count '" + countText + "'");
            String wordText = line.substring(tab + 1);
            String word = Words.clean(wordText);
            if (word == null) throw new WordFileException(number, "bad word '" + wordText + "'");
            if (!seen.add(word)) throw new WordFileException(number, "'" + word + "' is listed twice");
            pairs.add(new Match(word, count));
        }
        return pairs;
    }

    /** A word file holding matches, most searched first. */
    static String write(List<Match> matches) {
        StringBuilder out = new StringBuilder("# words ").append(matches.size()).append('\n');
        for (Match match : matches) out.append(match.count).append('\t').append(match.word).append('\n');
        return out.toString();
    }
}
