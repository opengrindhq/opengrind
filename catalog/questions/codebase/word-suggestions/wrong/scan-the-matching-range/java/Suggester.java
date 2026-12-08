import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/**
 * The suggestion service: the search box sends each search, and asks for suggestions as people type.
 *
 * <pre>
 * Suggester box = new Suggester();
 * box.add("rain", 12);
 * box.add("rainbow", 30);
 * box.suggest("rai", 5);    // [rainbow, rain]
 * </pre>
 */
public class Suggester {
    static final int MAX_COUNT = 1_000_000;

    private final PrefixTree tree = new PrefixTree();
    private final SearchLog log = new SearchLog();
    private final java.util.TreeMap<String, Integer> counts = new java.util.TreeMap<>(); // in alphabetical order

    /** A service as last night's word file left it. Throws WordFile.WordFileException for a damaged file. */
    public static Suggester load(String text) {
        Suggester box = new Suggester();
        for (Match pair : WordFile.read(text)) box.tree.put(pair.word, pair.count);
        return box;
    }

    /** Counts count more searches for word. A word not seen before starts with count. */
    public void add(String word, int count) {
        word = Words.clean(word);
        if (word == null || count < 1 || count > MAX_COUNT) {
            log.ignored();
            return;
        }
        tree.put(word, tree.count(word) + count);
        log.record(word, count);
        counts.put(word, tree.count(word));
    }

    /** How many times word has been searched, or 0. */
    public int count(String word) {
        word = Words.clean(word);
        return word == null ? 0 : tree.count(word);
    }

    /** Takes word and its count out of the service. Words that start with it stay. */
    public void remove(String word) {
        word = Words.clean(word);
        if (word != null) {
            tree.remove(word);
            counts.remove(word);
        }
    }

    /** Up to k words that start with prefix, in the order the box shows them. */
    public List<String> suggest(String prefix, int k) {
        prefix = Words.cleanPrefix(prefix);
        if (prefix == null) return new ArrayList<>();
        if (k <= 0) return new ArrayList<>();
        int want = Math.min(k, Ranking.MAX_SUGGESTIONS);
        java.util.PriorityQueue<Match> worstFirst = new java.util.PriorityQueue<>(Ranking.ORDER.reversed());
        for (Map.Entry<String, Integer> e : counts.subMap(prefix, true, prefix + Character.MAX_VALUE, false).entrySet()) {
            Match m = new Match(e.getKey(), e.getValue());
            if (worstFirst.size() < want) worstFirst.add(m);
            else if (Ranking.ORDER.compare(m, worstFirst.peek()) < 0) {
                worstFirst.poll();
                worstFirst.add(m);
            }
        }
        List<Match> best = new ArrayList<>(worstFirst);
        best.sort(Ranking.ORDER);
        List<String> shown = new ArrayList<>();
        for (Match m : best) shown.add(m.word);
        return shown;
    }

    // The support console and the nightly job.

    /** The suggestions for prefix as a table, with each word's count. */
    public String describe(String prefix, int k) {
        List<Match> rows = new ArrayList<>();
        for (String word : suggest(prefix, k)) rows.add(new Match(word, count(word)));
        return Report.table("suggestions for '" + prefix + "'", rows);
    }

    /** The n most searched words overall, as a table. */
    public String topWords(int n) {
        List<Match> ranked = Ranking.ranked(tree.words());
        return Report.table("most searched", ranked.subList(0, Math.max(0, Math.min(n, ranked.size()))));
    }

    /** How the counts spread: a few words searched often, most searched rarely. */
    public String tail() {
        return Report.bands(tree.words());
    }

    public String growth() {
        return Report.byFirstCharacter(tree.words());
    }

    /** What people have searched most in the last few hundred searches, as a table. */
    public String busiest(int n) {
        return Report.table("busiest lately", log.busiest(n));
    }

    public List<String> latest(int n) {
        List<String> lines = new ArrayList<>();
        for (Match search : log.latest(n)) lines.add(search.word + " +" + search.count);
        return lines;
    }

    /** Tonight's word file. */
    public String export() {
        return WordFile.write(Ranking.ranked(tree.words()));
    }

    public Map<String, Long> stats() {
        Map<String, Long> stats = new LinkedHashMap<>();
        stats.put("words", (long) tree.size());
        stats.put("nodes", (long) tree.nodes());
        stats.putAll(log.totals());
        return stats;
    }
}
