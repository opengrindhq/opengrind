class Solution {
    public int lcsOfThree(String a, String b, String c) {
        int n = a.length(), m = b.length(), k = c.length();
        int[][] prev = new int[m + 1][k + 1];
        for (int i = 1; i <= n; i++) {
            int[][] cur = new int[m + 1][k + 1];
            for (int j = 1; j <= m; j++) {
                for (int t = 1; t <= k; t++) {
                    if (a.charAt(i - 1) == b.charAt(j - 1) && b.charAt(j - 1) == c.charAt(t - 1)) {
                        cur[j][t] = prev[j - 1][t - 1] + 1;
                    } else {
                        cur[j][t] = Math.max(prev[j][t], Math.max(cur[j - 1][t], cur[j][t - 1]));
                    }
                }
            }
            prev = cur;
        }
        return prev[m][k];
    }
}
