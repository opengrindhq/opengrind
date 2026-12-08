class Solution {
    public int numberOfSequence(int n, int[] sick) {
        final long MOD = 1_000_000_007L;
        int total = n - sick.length;
        long[] fact = new long[total + 1];
        long[] pow2 = new long[n + 1];
        fact[0] = 1;
        pow2[0] = 1;
        for (int i = 1; i <= total; i++) fact[i] = fact[i - 1] * i % MOD;
        for (int i = 1; i <= n; i++) pow2[i] = pow2[i - 1] * 2 % MOD;
        // Modular inverse of fact[total] by repeated squaring; the others follow from it.
        long inv = 1, base = fact[total], e = MOD - 2;
        while (e > 0) {
            if ((e & 1) == 1) inv = inv * base % MOD;
            base = base * base % MOD;
            e >>= 1;
        }
        long[] invFact = new long[total + 1];
        invFact[total] = inv;
        for (int i = total; i >= 1; i--) invFact[i - 1] = invFact[i] * i % MOD;
        // Groups: before the first sick person, after the last, and between each neighbouring pair.
        int[] groups = new int[sick.length + 1];
        groups[0] = sick[0];
        groups[1] = n - 1 - sick[sick.length - 1];
        int k = 2;
        for (int i = 0; i + 1 < sick.length; i++) groups[k++] = sick[i + 1] - sick[i] - 1;
        long ans = fact[total];
        for (int g : groups) ans = ans * invFact[g] % MOD;
        // A group with sick people on both sides: two choices per member after the first.
        for (int i = 0; i + 1 < sick.length; i++) {
            int gap = sick[i + 1] - sick[i] - 1;
            if (gap > 0) ans = ans * pow2[gap - 1] % MOD;
        }
        return (int) ans;
    }
}
