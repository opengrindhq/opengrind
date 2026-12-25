class Solution {
    public int findMissing(String s) {
        int n = s.length();
        int[] cnt = new int[(n + 1) * 14];
        int[] val = new int[(n + 1) * 14];
        for (int L = 1; L <= 6; L++) cnt[at(n, L, 1)] = 1;
        for (int p = n - 1; p >= 1; p--) {
            for (int L = 1; L <= Math.min(6, p); L++) {
                if (!ok(s, p - L, p)) continue;
                int v = Integer.parseInt(s.substring(p - L, p));
                int plain = v + 1, skip = v + 2;
                for (int k = 0; k < 2; k++) {
                    int count = 0, skipped = 0;
                    for (int M = 1; M <= 6; M++) {
                        if (p + M > n || !ok(s, p, p + M)) continue;
                        int w = Integer.parseInt(s.substring(p, p + M));
                        if (w == plain) {
                            int c = cnt[at(p + M, M, k)];
                            if (c > 0) { count += c; skipped = val[at(p + M, M, k)]; }
                        } else if (w == skip && k == 0) {
                            int c = cnt[at(p + M, M, 1)];
                            if (c > 0) { count += c; skipped = plain; }
                        }
                    }
                    cnt[at(p, L, k)] = Math.min(count, 2);
                    val[at(p, L, k)] = skipped;
                }
            }
        }
        int total = 0, answer = 0;
        for (int first = 1; first <= Math.min(6, n); first++) {
            if (!ok(s, 0, first)) continue;
            int c = cnt[at(first, first, 0)];
            if (c > 0) { total += c; answer = val[at(first, first, 0)]; }
        }
        return total == 1 ? answer : -1;
    }

    private int at(int p, int L, int k) {
        return (p * 7 + L) * 2 + k;
    }

    private boolean ok(String s, int i, int j) {
        return j - i == 1 || s.charAt(i) != '0';
    }
}
