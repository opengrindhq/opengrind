class Solution {
    public int longestRepeatingSubsequence(String text) {
        int n = text.length();
        // best[i][j]: the answer using the first i letters for one copy and the first j letters for the other.
        // A copy with no letters spells nothing, so row 0 and column 0 stay 0.
        int[][] best = new int[n + 1][n + 1];
        for (int i = 1; i <= n; i++) {
            char a = text.charAt(i - 1);
            for (int j = 1; j <= n; j++) {
                char b = text.charAt(j - 1);
                int diag = best[i - 1][j - 1], up = best[i - 1][j], left = best[i][j - 1];
                int gain = i != j && a == b ? 1 : 0;  // the same letter, at two different indexes
                if (gain == 1) {
                    // Both copies end with this letter.
                    best[i][j] = diag + gain;
                } else {
                    // One copy drops its last letter: the first (up) or the second (left).
                    best[i][j] = Math.max(up, left);
                }
            }
        }
        return best[n][n];
    }
}
