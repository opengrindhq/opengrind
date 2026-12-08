class Solution {
    public int countGoodStrings(int low, int high, int zero, int one) {
        final long MOD = 1_000_000_007L;
        long[] ways = new long[high + 1];
        ways[0] = 1;
        for (int length = 1; length <= high; length++) {
            if (length >= zero) ways[length] += ways[length - zero];
            if (length >= one) ways[length] += ways[length - one];
            ways[length] %= MOD;
        }
        long total = 0;
        for (int length = low; length <= high; length++) {
            total = (total + ways[length]) % MOD;
        }
        return (int) total;
    }
}
