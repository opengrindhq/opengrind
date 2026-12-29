class Solution {
    private static final long MOD = 1000000007L;

    public int possibleStringCount(String word, int k) {
        List<Integer> runs = new ArrayList<>();
        for (int i = 0; i < word.length();) {
            int j = i;
            while (j < word.length() && word.charAt(j) == word.charAt(i)) j++;
            runs.add(j - i);
            i = j;
        }
        long total = 1;
        for (int length : runs) total = total * length % MOD;
        int r = runs.size();
        // Every run keeps at least one letter, so with k or more runs no text is too short.
        if (r >= k) return (int) total;

        // The r first letters are always there. A text is short when it has fewer than `need` extra letters.
        int need = k - r;
        int top = k + r + 2;
        long[] fact = new long[top + 1];
        long[] inv = new long[top + 1];
        fact[0] = 1;
        for (int i = 1; i <= top; i++) fact[i] = fact[i - 1] * i % MOD;
        inv[top] = power(fact[top], MOD - 2);
        for (int i = top; i > 0; i--) inv[i - 1] = inv[i] * i % MOD;

        // Pretend a run can give any number of extra letters. Going past a run's limit takes `length` extra letters.
        // forced[j] is the ways to push some runs past their limit with j extra letters: taken off for an odd number of runs.
        long[] forced = new long[need];
        forced[0] = 1;
        for (int length : runs) {
            if (length >= need) continue;
            long[] moved = new long[need];
            for (int j = length; j < need; j++) moved[j] = forced[j - length];
            for (int j = 0; j < need; j++) forced[j] = (forced[j] - moved[j] + MOD) % MOD;
        }

        long shortTexts = 0;
        for (int j = 0; j < need; j++) {
            // Up to `spare` extra letters are left to spread over the r runs, with no limit.
            int spare = need - 1 - j;
            long spread = fact[spare + r] * inv[r] % MOD * inv[spare] % MOD;
            shortTexts = (shortTexts + forced[j] * spread) % MOD;
        }
        return (int) (((total - shortTexts) % MOD + MOD) % MOD);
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
