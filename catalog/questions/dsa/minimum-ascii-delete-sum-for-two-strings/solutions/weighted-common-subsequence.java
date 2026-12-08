class Solution {
    public int minimumDeleteSum(String s1, String s2) {
        int m = s1.length(), n = s2.length();
        // prev[j]: the most valuable common subsequence of the first i-1 letters of s1 and the first j letters of s2
        int[] prev = new int[n + 1];
        int[] cur = new int[n + 1];
        int total = 0;
        for (int i = 0; i < m; i++) total += s1.charAt(i);
        for (int j = 0; j < n; j++) total += s2.charAt(j);
        for (int i = 1; i <= m; i++) {
            cur[0] = 0;
            for (int j = 1; j <= n; j++) {
                if (s1.charAt(i - 1) == s2.charAt(j - 1)) {
                    cur[j] = prev[j - 1] + s1.charAt(i - 1);
                } else {
                    cur[j] = Math.max(prev[j], cur[j - 1]);
                }
            }
            int[] swap = prev;
            prev = cur;
            cur = swap;
        }
        return total - 2 * prev[n];
    }
}
