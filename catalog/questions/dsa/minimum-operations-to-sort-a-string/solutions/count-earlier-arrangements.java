class Solution {
    public int minOperationsToSort(String s) {
        final long mod = 1_000_000_007L;
        int n = s.length();
        long[] fact = new long[n + 1];
        long[] invFact = new long[n + 1];
        fact[0] = 1;
        for (int i = 1; i <= n; i++) {
            fact[i] = fact[i - 1] * i % mod;
        }
        long inv = 1, base = fact[n];
        for (long e = mod - 2; e > 0; e >>= 1) {
            if ((e & 1) == 1) inv = inv * base % mod;
            base = base * base % mod;
        }
        invFact[n] = inv;
        for (int i = n; i > 0; i--) {
            invFact[i - 1] = invFact[i] * i % mod;
        }

        int[] count = new int[26];
        for (int i = 0; i < n; i++) count[s.charAt(i) - 'a']++;
        long answer = 0;
        for (int i = 0; i < n; i++) {
            int letter = s.charAt(i) - 'a';
            long smaller = 0;
            for (int c = 0; c < letter; c++) smaller += count[c];
            if (smaller > 0) {
                long weight = 1;
                for (int c = 0; c < 26; c++) weight = weight * invFact[count[c]] % mod;
                answer = (answer + fact[n - i - 1] * weight % mod * smaller) % mod;
            }
            count[letter]--;
        }
        return (int) answer;
    }
}
