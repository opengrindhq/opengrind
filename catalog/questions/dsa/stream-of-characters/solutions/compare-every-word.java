class StreamChecker {
    private final String[] words;
    private final StringBuilder stream = new StringBuilder();

    public StreamChecker(String[] words) {
        this.words = words;
    }

    public boolean query(char letter) {
        stream.append(letter);
        // Try every word against the end of the whole stream.
        for (int i = 0; i < words.length; i++) {
            String word = words[i];
            if (word.length() > stream.length()) continue;  // not enough letters have arrived for this word
            int start = stream.length() - word.length();
            if (matchesAt(start, word)) return true;
        }
        return false;
    }

    private boolean matchesAt(int start, String word) {
        for (int k = word.length() - 1; k >= 0; k--) {
            if (stream.charAt(start + k) != word.charAt(k)) return false;
        }
        return true;
    }
}
