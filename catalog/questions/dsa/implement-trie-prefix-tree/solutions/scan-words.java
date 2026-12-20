class Trie {
    private final List<String> words = new ArrayList<>();

    public Trie() {
    }

    public void insert(String word) {
        words.add(word);
    }

    public boolean search(String word) {
        for (int i = 0; i < words.size(); i++) {
            String w = words.get(i);
            if (w.equals(word)) return true;
        }
        return false;
    }

    public boolean startsWith(String prefix) {
        for (int i = 0; i < words.size(); i++) {
            String w = words.get(i);
            if (w.startsWith(prefix)) return true;
        }
        return false;
    }
}
