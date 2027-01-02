import java.util.*;

class Solution {
    public int longestPalindromicSubsequence(String s, int k) {
        int n = s.length();
        // best[i][j][c]: the longest palindromic subsequence of s[i..j] that costs at most c operations.
        int[][][] best = new int[n][n][];
        for (int p = 0; p < n; p++) {
            best[p][p] = new int[k + 1];
            Arrays.fill(best[p][p], 1);
        }
        for (int length = 2; length <= n; length++) {
            for (int i = 0; i + length - 1 < n; i++) {
                int j = i + length - 1;
                char first = s.charAt(i), last = s.charAt(j);
                int gap = Math.abs(first - last);
                // The shorter way around the alphabet, since it wraps from a to z.
                int cost = Math.min(gap, 26 - gap);
                // Drop the first letter or the last letter.
                int[] withoutFirst = best[i + 1][j];
                int[] withoutLast = best[i][j - 1];
                int[] row = new int[k + 1];
                for (int c = 0; c <= k; c++) {
                    row[c] = Math.max(withoutFirst[c], withoutLast[c]);
                }
                // Keep both ends as a matched pair, paying its cost, and add the best palindrome inside.
                for (int c = cost; c <= k; c++) {
                    int inside = length > 2 ? best[i + 1][j - 1][c - cost] : 0;
                    row[c] = Math.max(row[c], inside + 2);
                }
                best[i][j] = row;
            }
        }
        return best[0][n - 1][k];
    }
}
