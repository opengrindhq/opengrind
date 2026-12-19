class Solution {
    public int longestCommonSubsequence(String text1, String text2) {
        int m = text1.length(), n = text2.length();
        // above[j]: the answer for the first i - 1 letters of text1 and the first j of text2.
        // An empty beginning shares nothing, so the row before the first letter is all 0.
        int[] above = new int[n + 1];
        for (int i = 1; i <= m; i++) {
            char a = text1.charAt(i - 1);
            int[] row = new int[n + 1];
            for (int j = 1; j <= n; j++) {
                char b = text2.charAt(j - 1);
                int diag = above[j - 1], up = above[j], left = row[j - 1];
                if (a == b) {
                    // Both beginnings end in the same letter: end the shared letters with it.
                    row[j] = diag + 1;
                } else if (up >= left) {
                    // The letters differ, so one is not used: drop a (up) or drop b (left).
                    row[j] = up;
                } else {
                    row[j] = left;
                }
            }
            above = row;
        }
        return above[n];
    }
}
