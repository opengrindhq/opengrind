class Trie {
    private final List<String> words = new ArrayList<>();

    public Trie() {
    }

    public void insert(String word) {
        words.add(word);
    }

    public int countWordsEqualTo(String word) {
        int matches = 0;
        for (String stored : words) {
            if (stored.equals(word)) matches++;
        }
        return matches;
    }

    public int countWordsStartingWith(String prefix) {
        int matches = 0;
        for (String stored : words) {
            if (stored.startsWith(prefix)) matches++;
        }
        return matches;
    }

    public void erase(String word) {
        words.remove(word);  // takes out one copy only
    }
}
