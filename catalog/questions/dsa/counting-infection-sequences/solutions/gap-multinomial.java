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
        // Every way to line up the healthy people, allowed or not.
        long ans = fact[total];
        int start = 0;
        // Each sick person closes the group of healthy people before them; n closes the last group.
        for (int i = 0; i <= sick.length; i++) {
            int end = i < sick.length ? sick[i] : n;
            int size = end - start;
            long allowed = 1;
            // Sick on both sides: two choices for everyone but the last one left.
            if (start > 0 && end < n && size > 0) allowed = pow2[size - 1];
            // Of this group's line-ups, keep only the allowed ones.
            ans = ans * invFact[size] % MOD * allowed % MOD;
            start = end + 1;
        }
        return (int) ans;
    }
}
