class Solution {
    public int shortestWordDistance(String[] words, String word1, String word2) {
        int best = words.length, last1 = -1, last2 = -1;
        for (int i = 0; i < words.length; i++) {
            String word = words[i];
            if (word.equals(word1) && word.equals(word2)) {
                if (last1 != -1) {
                    int gap = i - last1;
                    best = Math.min(best, gap);
                }
                last1 = i;
            } else if (word.equals(word1)) {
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
