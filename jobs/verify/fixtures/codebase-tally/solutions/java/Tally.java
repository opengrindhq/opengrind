public class Tally {
    private final Map<String, Integer> counts = new HashMap<>();
    private int added = 0;

    public void add(String text) {
        for (String word : Split.wordsOf(text)) {
            counts.merge(word.toLowerCase(), 1, Integer::sum);
            added++;
        }
    }

    public int count(String word) {
        return counts.getOrDefault(word.toLowerCase(), 0);
    }

    public int total() {
        return added;
    }
}
