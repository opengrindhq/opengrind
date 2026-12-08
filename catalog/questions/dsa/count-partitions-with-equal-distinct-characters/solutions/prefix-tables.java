class Solution {
    public int countPartitions(String s) {
        final long MOD = 1_000_000_007L;
        int n = s.length();
        long[][] ways = new long[27][n + 1];
        for (int d = 1; d <= 26; d++) ways[d][0] = 1;
        for (int i = 1; i <= n; i++) {
            boolean[] seen = new boolean[26];
            int distinct = 0;
            for (int j = i - 1; j >= 0; j--) {
                int c = s.charAt(j) - 'a';
                if (!seen[c]) {
                    seen[c] = true;
                    distinct++;
                }
                ways[distinct][i] = (ways[distinct][i] + ways[distinct][j]) % MOD;
            }
        }
        long total = 0;
        for (int d = 1; d <= 26; d++) total = (total + ways[d][n]) % MOD;
        return (int) total;
    }
}
