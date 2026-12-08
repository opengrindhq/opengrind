class Solution {
    private static final long MOD = 1_000_000_007L;

    private static long powMod(long base, long exp) {
        long result = 1;
        base %= MOD;
        while (exp > 0) {
            if ((exp & 1) == 1) result = result * base % MOD;
            base = base * base % MOD;
            exp >>= 1;
        }
        return result;
    }

    public int countSentenceAnagrams(String s) {
        int n = s.length();
        long[] fact = new long[n + 1];
        long[] invFact = new long[n + 1];
        fact[0] = 1;
        for (int i = 1; i <= n; i++) fact[i] = fact[i - 1] * i % MOD;
        invFact[n] = powMod(fact[n], MOD - 2);
        for (int i = n; i > 0; i--) invFact[i - 1] = invFact[i] * i % MOD;

        long total = 1;
        int i = 0;
        while (i < n) {
            int j = i;
            int[] letters = new int[26];
            while (j < n && s.charAt(j) != ' ') {
                letters[s.charAt(j) - 'a']++;
                j++;
            }
            long ways = fact[j - i];
            for (int c : letters) ways = ways * invFact[c] % MOD;
            total = total * ways % MOD;
            i = j + 1;
        }
        return (int) total;
    }
}
