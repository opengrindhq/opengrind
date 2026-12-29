class Solution {
    public int minOperationsToSort(String s) {
        final long mod = 1_000_000_007L;
        int n = s.length();
        long[] fact = new long[n + 1];
        long[] invFact = new long[n + 1];
        fact[0] = 1;
        for (int k = 1; k <= n; k++) {
            fact[k] = fact[k - 1] * k % mod;
        }
        // invFact[k] divides by fact[k] under the modulus.
        long inv = 1, base = fact[n];
        for (long e = mod - 2; e > 0; e >>= 1) {
            if ((e & 1) == 1) inv = inv * base % mod;
            base = base * base % mod;
        }
        invFact[n] = inv;
        for (int k = n; k > 0; k--) {
            invFact[k - 1] = invFact[k] * k % mod;
        }

        int[] count = new int[26];
        for (int i = 0; i < n; i++) count[s.charAt(i) - 'a']++;
        long answer = 0;
        for (int i = 0; i < n; i++) {
            int letter = s.charAt(i) - 'a';
            long smaller = 0;
            for (int c = 0; c < letter; c++) smaller += count[c];
            long orders = fact[n - i - 1]; // orders of the letters behind this place
            long toldApart = smaller * orders % mod; // as if equal letters were different
            long added = toldApart;
            if (smaller > 0) {
                for (int c : count) added = added * invFact[c] % mod; // c equal letters in any order are one string
            }
            answer = (answer + added) % mod;
            count[letter]--;
        }
        return (int) answer;
    }
}
