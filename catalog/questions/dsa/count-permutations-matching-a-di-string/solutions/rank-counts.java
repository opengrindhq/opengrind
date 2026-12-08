class Solution {
    public int countDiPermutations(String s) {
        final long MOD = 1_000_000_007L;
        long[] ways = {1};
        for (char c : s.toCharArray()) {
            int m = ways.length;
            long[] prefix = new long[m + 1];
            for (int k = 0; k < m; k++) prefix[k + 1] = (prefix[k] + ways[k]) % MOD;
            long[] next = new long[m + 1];
            for (int j = 0; j <= m; j++) {
                next[j] = c == 'I' ? prefix[j] : (prefix[m] - prefix[j] + MOD) % MOD;
            }
            ways = next;
        }
        long total = 0;
        for (long w : ways) total = (total + w) % MOD;
        return (int) total;
    }
}
