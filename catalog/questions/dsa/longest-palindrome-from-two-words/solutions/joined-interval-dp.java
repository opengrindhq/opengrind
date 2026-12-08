class Solution {
    public int longestPalindrome(String word1, String word2) {
        int split = word1.length();
        String s = word1 + word2;
        int n = s.length();
        int best = 0;
        int[] below = new int[n];
        for (int i = n - 1; i >= 0; i--) {
            int[] row = new int[n];
            row[i] = 1;
            for (int j = i + 1; j < n; j++) {
                if (s.charAt(i) == s.charAt(j)) {
                    row[j] = below[j - 1] + 2;
                    // Only a pair with its left letter in word1 and its right letter in word2 may score.
                    if (i < split && split <= j) best = Math.max(best, row[j]);
                } else {
                    row[j] = Math.max(below[j], row[j - 1]);
                }
            }
            below = row;
        }
        return best;
    }
}
