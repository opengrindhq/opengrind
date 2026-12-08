class Solution {
    public int minInsertions(String s) {
        int n = s.length();
        // cost[i][j]: the fewest insertions that make s[i..j] a palindrome.
        int[][] cost = new int[n][n];
        for (int i = n - 2; i >= 0; i--) {
            for (int j = i + 1; j < n; j++) {
                if (s.charAt(i) == s.charAt(j)) cost[i][j] = cost[i + 1][j - 1];
                else cost[i][j] = 1 + Math.min(cost[i + 1][j], cost[i][j - 1]);
            }
        }
        return cost[0][n - 1];
    }
}
