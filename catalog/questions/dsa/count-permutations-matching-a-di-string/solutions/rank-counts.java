class Solution {
    public int countDiPermutations(String s) {
        final long MOD = 1_000_000_007L;
        // ways[j]: arrangements of the numbers placed so far whose last number has rank j among them.
        long[] ways = {1};
        for (char letter : s.toCharArray()) {
            int m = ways.length;
            // prefix[j]: the sum of the first j counts, so the ranks below j.
            long[] prefix = new long[m + 1];
            for (int k = 0; k < m; k++) prefix[k + 1] = (prefix[k] + ways[k]) % MOD;
            long whole = prefix[m];
            long[] next = new long[m + 1];
            for (int j = 0; j <= m; j++) {
                // A rise needs the ranks below j; a fall needs j or higher.
                next[j] = letter == 'I' ? prefix[j] : (whole - prefix[j] + MOD) % MOD;
            }
            ways = next;
        }
        long total = 0;
        for (long w : ways) total = (total + w) % MOD;
        return (int) total;
    }
}
