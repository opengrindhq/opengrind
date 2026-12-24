class WordDistance {
    private final String[] words;

    public WordDistance(String[] words) {
        this.words = words;
    }

    public int shortest(String word1, String word2) {
        // Reads the whole list again on every question.
        int best = words.length, last1 = -1, last2 = -1;
        for (int i = 0; i < words.length; i++) {
            String word = words[i];
            if (word.equals(word1)) {
                last1 = i;
                if (last2 != -1) {
                    int gap = i - last2;
                    best = Math.min(best, gap);
                }
            } else if (word.equals(word2)) {
                last2 = i;
                if (last1 != -1) {
                    int gap = i - last1;
                    best = Math.min(best, gap);
                }
            }
        }
        return best;
    }
}
