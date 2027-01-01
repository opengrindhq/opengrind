import java.util.Arrays;

class Solution {
    private static final long MOD = 1_000_000_007L;

    private int[] cnt, kinds, toEven, toOdd;  // toEven, toOdd: how the copies of each digit are shared
    private int half, evenSlots, oddSlots;
    private long[] fact, inv;

    public int countBalancedPermutations(String num) {
        cnt = new int[10];
        for (char ch : num.toCharArray()) cnt[ch - '0']++;
        int total = 0;
        for (int d = 0; d < 10; d++) total += d * cnt[d];
        if (total % 2 != 0) return 0;
        half = total / 2;
        int length = num.length();
        evenSlots = (length + 1) / 2;
        oddSlots = length / 2;

        fact = new long[length + 1];
        inv = new long[length + 1];
        fact[0] = 1;
        for (int i = 1; i <= length; i++) fact[i] = fact[i - 1] * i % MOD;
        for (int i = 0; i <= length; i++) inv[i] = power(fact[i], MOD - 2);

        int found = 0;
        kinds = new int[10];
        for (int d = 0; d < 10; d++) if (cnt[d] > 0) kinds[found++] = d;
        kinds = Arrays.copyOf(kinds, found);
        toEven = new int[found];
        toOdd = new int[found];
        return (int) share(0, 0, 0);
    }

    private long share(int at, int filled, int evenSum) {
        if (at == kinds.length) {
            if (filled != evenSlots || evenSum != half) return 0;
            long evenOrders = fact[evenSlots], oddOrders = fact[oddSlots];
            for (int k = 0; k < kinds.length; k++) {
                evenOrders = evenOrders * inv[toEven[k]] % MOD;
                oddOrders = oddOrders * inv[toOdd[k]] % MOD;
            }
            return evenOrders * oddOrders % MOD;
        }
        int d = kinds[at];
        long count = 0;
        for (int e = 0; e <= Math.min(cnt[d], evenSlots - filled); e++) {
            if (evenSum + d * e > half) break;
            toEven[at] = e;
            toOdd[at] = cnt[d] - e;
            count = (count + share(at + 1, filled + e, evenSum + d * e)) % MOD;
        }
        return count;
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
