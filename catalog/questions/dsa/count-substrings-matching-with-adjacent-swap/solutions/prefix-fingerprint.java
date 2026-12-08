class Solution {
    private static final long MOD1 = 67108859L;
    private static final long MOD2 = 33554393L;
    private static final long BASE = 131L;

    private static long[] prefixHash(String t, long mod) {
        long[] h = new long[t.length() + 1];
        for (int i = 0; i < t.length(); i++) h[i + 1] = (h[i] * BASE + t.charAt(i)) % mod;
        return h;
    }

    private static long get(long[] h, long[] pw, long mod, int l, int r) {
        return ((h[r] - h[l] * pw[r - l]) % mod + mod) % mod;
    }

    public int countMatches(String s, String u) {
        int n = s.length(), m = u.length();
        long[] pw1 = new long[n + 1], pw2 = new long[n + 1];
        pw1[0] = 1;
        pw2[0] = 1;
        for (int i = 0; i < n; i++) {
            pw1[i + 1] = pw1[i] * BASE % MOD1;
            pw2[i + 1] = pw2[i] * BASE % MOD2;
        }
        long[] hs1 = prefixHash(s, MOD1), hs2 = prefixHash(s, MOD2);
        long[] hu1 = prefixHash(u, MOD1), hu2 = prefixHash(u, MOD2);
        Set<Long> targets = new HashSet<>();
        targets.add(get(hu1, pw1, MOD1, 0, m) * MOD2 + get(hu2, pw2, MOD2, 0, m));
        for (int k = 0; k + 1 < m; k++) {
            long a = u.charAt(k + 1), b = u.charAt(k);
            long t1 = (get(hu1, pw1, MOD1, 0, k) * pw1[m - k] + (a * BASE + b) * pw1[m - k - 2] + get(hu1, pw1, MOD1, k + 2, m)) % MOD1;
            long t2 = (get(hu2, pw2, MOD2, 0, k) * pw2[m - k] + (a * BASE + b) * pw2[m - k - 2] + get(hu2, pw2, MOD2, k + 2, m)) % MOD2;
            targets.add(t1 * MOD2 + t2);
        }
        int count = 0;
        for (int i = 0; i + m <= n; i++) {
            long key = get(hs1, pw1, MOD1, i, i + m) * MOD2 + get(hs2, pw2, MOD2, i, i + m);
            if (targets.contains(key)) count++;
        }
        return count;
    }
}
