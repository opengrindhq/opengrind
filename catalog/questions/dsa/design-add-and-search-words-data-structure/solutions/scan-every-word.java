class WordDictionary {
    private final List<String> words = new ArrayList<>();

    public WordDictionary() {}

    public void addWord(String word) {
        words.add(word);
    }

    public boolean search(String word) {
        for (int i = 0; i < words.size(); i++) {
            String stored = words.get(i);
            int j = 0;  // how many letters agree so far, where a dot agrees with any letter
            if (stored.length() != word.length()) continue;  // a word of another length can never match
            while (j < word.length() && (word.charAt(j) == '.' || word.charAt(j) == stored.charAt(j))) j++;
            if (j == word.length()) return true;
        }
        return false;
    }
}
