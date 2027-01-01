class Solution {
    private static final long MOD1 = 67108859L;
    private static final long MOD2 = 33554393L;
    private static final long BASE = 131L;

    private static long[] prefixNumbers(String text, long mod) {
        long[] h = new long[text.length() + 1];
        for (int i = 0; i < text.length(); i++) h[i + 1] = (h[i] * BASE + text.charAt(i)) % mod;
        return h;
    }

    // The number of the letters from l up to, not including, r.
    private static long cut(long[] h, long[] pw, long mod, int l, int r) {
        return ((h[r] - h[l] * pw[r - l]) % mod + mod) % mod;
    }

    public int countMatches(String s, String u) {
        int n = s.length(), m = u.length();
        long[] pw1 = new long[n + 1], pw2 = new long[n + 1];
        pw1[0] = 1;
        pw2[0] = 1;
        for (int j = 0; j < n; j++) {
            pw1[j + 1] = pw1[j] * BASE % MOD1;
            pw2[j + 1] = pw2[j] * BASE % MOD2;
        }
        long[] hs1 = prefixNumbers(s, MOD1), hs2 = prefixNumbers(s, MOD2);
        long[] hu1 = prefixNumbers(u, MOD1), hu2 = prefixNumbers(u, MOD2);

        // The two numbers of u itself, then of u with positions k and k + 1 swapped.
        long[] first = new long[m + 1], second = new long[m + 1];
        first[0] = hu1[m];
        second[0] = hu2[m];
        Set<Long> targets = new HashSet<>();
        targets.add(first[0] * MOD2 + second[0]);
        for (int k = 0; k + 1 < m; k++) {
            long swapped = u.charAt(k + 1) * BASE + u.charAt(k);
            long before = cut(hu1, pw1, MOD1, 0, k) * pw1[m - k];
            long pair = swapped * pw1[m - k - 2];
            long after = cut(hu1, pw1, MOD1, k + 2, m);
            first[k + 1] = (before + pair + after) % MOD1;

            long before2 = cut(hu2, pw2, MOD2, 0, k) * pw2[m - k];
            long pair2 = swapped * pw2[m - k - 2];
            long after2 = cut(hu2, pw2, MOD2, k + 2, m);
            second[k + 1] = (before2 + pair2 + after2) % MOD2;
            targets.add(first[k + 1] * MOD2 + second[k + 1]);
        }

        int count = 0;
        for (int i = 0; i + m <= n; i++) {
            long window1 = cut(hs1, pw1, MOD1, i, i + m);
            long window2 = cut(hs2, pw2, MOD2, i, i + m);
            if (targets.contains(window1 * MOD2 + window2)) count++;
        }
        return count;
    }
}
