public class Tally {
    private final Map<String, Integer> counts = new HashMap<>();

    public void add(String text) {
        for (String word : Split.wordsOf(text)) {
            counts.merge(word, 1, Integer::sum);
        }
    }

    public int count(String word) {
        return counts.get(word.toLowerCase());
    }
}
