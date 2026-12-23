class Solution {
    public boolean isInterleave(String s1, String s2, String s3) {
        int m = s1.length(), n = s2.length();
        if (m + n != s3.length()) return false;
        // dp[j]: can the first i letters of s1 and the first j letters of s2 make the first i + j letters of s3?
        boolean[] dp = new boolean[n + 1];
        dp[0] = true;
        for (int j = 1; j <= n; j++) {
            char letter = s3.charAt(j - 1), s2Letter = s2.charAt(j - 1);
            dp[j] = dp[j - 1] && s2Letter == letter;
        }
        for (int i = 1; i <= m; i++) {
            char letter = s3.charAt(i - 1), s1Letter = s1.charAt(i - 1);
            dp[0] = dp[0] && s1Letter == letter;
            for (int j = 1; j <= n; j++) {
                letter = s3.charAt(i + j - 1);
                char s2Letter = s2.charAt(j - 1);
                boolean above = dp[j], left = dp[j - 1]; // dp[j] still holds the row above, dp[j - 1] already this row
                boolean fromS1 = above && s1Letter == letter;
                boolean fromS2 = left && s2Letter == letter;
                dp[j] = fromS1 || fromS2;
            }
        }
        return dp[n];
    }
}
