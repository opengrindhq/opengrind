class StreamChecker {
    private final Set<String> words;
    private int longest = 0;
    private String recent = "";

    public StreamChecker(String[] words) {
        this.words = new HashSet<>(Arrays.asList(words));
        for (String w : words) longest = Math.max(longest, w.length());
    }

    public boolean query(char letter) {
        // Keep only the letters that could still be part of a word.
        recent += letter;
        if (recent.length() > longest) recent = recent.substring(1);
        for (int length = 1; length <= recent.length(); length++) {
            int start = recent.length() - length;
            String ending = recent.substring(start);
            if (words.contains(ending)) return true;
        }
        return false;
    }
}
