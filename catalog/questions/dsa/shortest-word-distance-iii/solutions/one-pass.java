class Solution {
    public int shortestWordDistance(String[] words, String word1, String word2) {
        int best = words.length, last1 = -1, last2 = -1;
        for (int i = 0; i < words.length; i++) {
            if (words[i].equals(word1) && words[i].equals(word2)) {
                if (last1 != -1) best = Math.min(best, i - last1);
                last1 = i;
            } else if (words[i].equals(word1)) {
                last1 = i;
                if (last2 != -1) best = Math.min(best, i - last2);
            } else if (words[i].equals(word2)) {
                last2 = i;
                if (last1 != -1) best = Math.min(best, i - last1);
            }
        }
        return best;
    }
}
