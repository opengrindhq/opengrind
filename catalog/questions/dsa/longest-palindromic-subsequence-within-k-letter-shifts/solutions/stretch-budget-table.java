class Solution {
    public int longestPalindromicSubsequence(String s, int k) {
        int n = s.length();
        // best[i][j][c]: the longest palindromic subsequence of s[i..j] that costs at most c operations.
        int[][][] best = new int[n][n][];
        for (int length = 1; length <= n; length++) {
            for (int i = 0; i + length - 1 < n; i++) {
                int j = i + length - 1;
                if (i == j) {
                    best[i][j] = new int[k + 1];
                    Arrays.fill(best[i][j], 1);
                    continue;
                }
                int gap = Math.abs(s.charAt(i) - s.charAt(j));
                // The shorter way around the alphabet, since it wraps from a to z.
                int cost = Math.min(gap, 26 - gap);
                int[] row = new int[k + 1];
                for (int c = 0; c <= k; c++) {
                    row[c] = Math.max(best[i + 1][j][c], best[i][j - 1][c]);
                }
                if (cost <= k) {
                    for (int c = cost; c <= k; c++) {
                        int inner = (j > i + 1) ? best[i + 1][j - 1][c - cost] : 0;
                        row[c] = Math.max(row[c], inner + 2);
                    }
                }
                best[i][j] = row;
            }
        }
        return best[0][n - 1][k];
    }
}
