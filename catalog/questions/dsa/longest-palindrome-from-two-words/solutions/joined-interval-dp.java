class Solution {
    public int longestPalindrome(String word1, String word2) {
        int split = word1.length();
        String s = word1 + word2;
        int n = s.length();
        int best = 0;
        int[] under = new int[n]; // the row for the stretches that start one letter later
        for (int i = n - 1; i >= 0; i--) {
            char first = s.charAt(i);
            int[] row = new int[n];
            row[i] = 1;
            for (int j = i + 1; j < n; j++) {
                char last = s.charAt(j);
                if (first == last) {
                    int inside = under[j - 1];
                    row[j] = inside + 2;
                } else {
                    // Both ends can't stay: drop the first (below) or the last (left).
                    int below = under[j], left = row[j - 1];
                    row[j] = Math.max(below, left);
                }
                // Only a pair with its first letter in word1 and its last in word2 may score.
                boolean scores = first == last && i < split && split <= j;
                if (scores) best = Math.max(best, row[j]);
            }
            under = row;
        }
        return best;
    }
}
