class Trie {
    private final Map<String, Integer> equal = new HashMap<>();     // whole word -> stored copies of it
    private final Map<String, Integer> prefixes = new HashMap<>();  // prefix -> stored copies that start with it

    private void change(String word, int step) {
        equal.merge(word, step, Integer::sum);
        for (int end = 1; end <= word.length(); end++) {
            prefixes.merge(word.substring(0, end), step, Integer::sum);
        }
    }

    public Trie() {
    }

    public void insert(String word) {
        change(word, 1);
    }

    public int countWordsEqualTo(String word) {
        return equal.getOrDefault(word, 0);
    }

    public int countWordsStartingWith(String prefix) {
        return prefixes.getOrDefault(prefix, 0);
    }

    public void erase(String word) {
        change(word, -1);
    }
}
