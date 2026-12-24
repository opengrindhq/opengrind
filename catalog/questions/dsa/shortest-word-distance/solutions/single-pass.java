class Solution {
    public int shortestDistance(String[] words, String word1, String word2) {
        int last1 = -1, last2 = -1;
        int best = words.length;
        for (int i = 0; i < words.length; i++) {
            if (words[i].equals(word1)) last1 = i;
            else if (words[i].equals(word2)) last2 = i;
            if (last1 >= 0 && last2 >= 0) {
                int gap = Math.abs(last1 - last2);
                best = Math.min(best, gap);
            }
        }
        return best;
    }
}
