import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;

/** The order the search box shows matching words in. */
final class Ranking {
    static final int MAX_SUGGESTIONS = 10; // the box has room for ten lines

    /** The box's order: the most searched first. */
    static final Comparator<Match> ORDER =
            Comparator.comparingInt((Match m) -> m.count).thenComparing(m -> m.word).reversed();

    private Ranking() {}

    /** The matches in the box's order. */
    static List<Match> ranked(List<Match> matches) {
        List<Match> sorted = new ArrayList<>(matches);
        sorted.sort(ORDER);
        return sorted;
    }

    /** The words of the first k matches in the box's order, at most MAX_SUGGESTIONS of them. */
    static List<String> best(List<Match> matches, int k) {
        List<String> words = new ArrayList<>();
        if (k <= 0) return words;
        k = Math.min(k, MAX_SUGGESTIONS);
        for (Match match : ranked(matches)) {
            if (words.size() == k) break;
            words.add(match.word);
        }
        return words;
    }
}
