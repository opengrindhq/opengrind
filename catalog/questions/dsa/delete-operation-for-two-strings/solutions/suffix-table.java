class Solution {
    public int minDistance(String word1, String word2) {
        int n = word1.length(), m = word2.length();
        // steps[i][j]: deletions needed to make word1 from i and word2 from j equal.
        int[][] steps = new int[n + 1][m + 1];
        for (int i = n; i >= 0; i--) {
            for (int j = m; j >= 0; j--) {
                if (i == n) steps[i][j] = m - j;
                else if (j == m) steps[i][j] = n - i;
                else if (word1.charAt(i) == word2.charAt(j)) steps[i][j] = steps[i + 1][j + 1];
                else {
                    // One step: delete word1[i] (the cell below) or word2[j] (the cell to the right).
                    int drop1 = steps[i + 1][j], drop2 = steps[i][j + 1];
                    steps[i][j] = 1 + Math.min(drop1, drop2);
                }
            }
        }
        return steps[0][0];
    }
}
