class Solution {
    public int minInsertions(String s) {
        int n = s.length();
        // cost[i][j]: the fewest insertions that make s[i..j] a palindrome. One letter, or none, stays 0.
        int[][] cost = new int[n][n];
        for (int i = n - 2; i >= 0; i--) {
            char first = s.charAt(i);
            for (int j = i + 1; j < n; j++) {
                char last = s.charAt(j);
                int inside = cost[i + 1][j - 1], below = cost[i + 1][j], left = cost[i][j - 1];
                // Matching ends are partners: only the piece between them needs work.
                if (first == last) cost[i][j] = inside;
                // Else insert a partner for the first letter (below) or for the last (left).
                else cost[i][j] = 1 + Math.min(below, left);
            }
        }
        return cost[0][n - 1];
    }
}
