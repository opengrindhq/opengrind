class Solution {
    private static final long MOD = 1000000007L;

    public int possibleStringCount(String word, int k) {
        List<Long> runList = new ArrayList<>();
        for (int i = 0; i < word.length();) {
            int j = i;
            while (j < word.length() && word.charAt(j) == word.charAt(i)) j++;
            runList.add((long) (j - i));
            i = j;
        }
        long total = 1;
        for (long length : runList) total = total * length % MOD;
        int r = runList.size();
        // Every run keeps at least one letter, so with k or more runs no text is too short.
        if (r >= k) return (int) total;

        int K = k - r;
        int top = k + r + 2;
        long[] fact = new long[top + 1];
        long[] inv = new long[top + 1];
        fact[0] = 1;
        for (int i = 1; i <= top; i++) fact[i] = fact[i - 1] * i % MOD;
        inv[top] = power(fact[top], MOD - 2);
        for (int i = top; i > 0; i--) inv[i - 1] = inv[i] * i % MOD;

        long[] Q = new long[K];
        Q[0] = 1;
        for (long lengthValue : runList) {
            int length = (int) lengthValue;
            if (length >= K) continue;
            for (int j = K - 1; j >= length; j--) Q[j] = ((Q[j] - Q[j - length]) % MOD + MOD) % MOD;
        }

        long shortSum = 0;
        for (int j = 0; j < K; j++) {
            int m = K - 1 - j + r;
            long c = fact[m] * inv[r] % MOD * inv[m - r] % MOD;
            shortSum = (shortSum + Q[j] * c) % MOD;
        }
        return (int) (((total - shortSum) % MOD + MOD) % MOD);
    }

    private static long power(long base, long exp) {
        long result = 1;
        base %= MOD;
        while (exp > 0) {
            if ((exp & 1) == 1) result = result * base % MOD;
            base = base * base % MOD;
            exp >>= 1;
        }
        return result;
    }
}
