public class Tally {
    private final List<String> seen = new ArrayList<>();

    public void add(String text) {
        for (String word : Split.wordsOf(text)) seen.add(word.toLowerCase());
    }

    public int count(String word) {
        String w = word.toLowerCase();
        int n = 0;
        for (String s : seen) {
            if (s.equals(w)) n++;
        }
        return n;
    }

    public int total() {
        return seen.size();
    }
}
