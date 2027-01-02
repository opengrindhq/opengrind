class Solution {
    private static final long MOD = 1_000_000_007L;

    public int countBalancedPermutations(String num) {
        int[] cnt = new int[10];
        for (char ch : num.toCharArray()) cnt[ch - '0']++;
        int total = 0;
        for (int d = 0; d < 10; d++) total += d * cnt[d];
        if (total % 2 != 0) return 0;
        int half = total / 2;
        int length = num.length();
        int evenSlots = (length + 1) / 2, oddSlots = length / 2;

        long[] fact = new long[length + 1], inv = new long[length + 1];
        fact[0] = 1;
        for (int i = 1; i <= length; i++) fact[i] = fact[i - 1] * i % MOD;
        for (int i = 0; i <= length; i++) inv[i] = power(fact[i], MOD - 2);

        // ways[j][s]: weight of choosing j digits for even indices with sum s, over the digit values so far.
        long[][] ways = new long[evenSlots + 1][half + 1];
        ways[0][0] = 1;
        for (int d = 0; d < 10; d++) {
            if (cnt[d] == 0) continue;
            long[][] nxt = new long[evenSlots + 1][half + 1];
            for (int j = 0; j <= evenSlots; j++) {
                for (int s = 0; s <= half; s++) {
                    long v = ways[j][s];
                    if (v == 0) continue;
                    for (int e = 0; e <= Math.min(cnt[d], evenSlots - j); e++) {
                        if (s + d * e > half) break;
                        long w = v * inv[e] % MOD * inv[cnt[d] - e] % MOD;
                        nxt[j + e][s + d * e] = (nxt[j + e][s + d * e] + w) % MOD;
                    }
                }
            }
            ways = nxt;
        }
        return (int) (ways[evenSlots][half] * fact[evenSlots] % MOD * fact[oddSlots] % MOD);
    }

    private static long power(long b, long e) {
        long r = 1;
        b %= MOD;
        while (e > 0) {
            if ((e & 1) == 1) r = r * b % MOD;
            b = b * b % MOD;
            e >>= 1;
        }
        return r;
    }
}
