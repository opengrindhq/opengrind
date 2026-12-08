class Solution {
    public int minimumScore(String s, String t) {
        int n = s.length(), m = t.length();

        // pre[a] is the earliest position in s where the first a characters of t can end.
        int[] pre = new int[m + 1];
        int count = 1;
        pre[0] = -1;
        int p = 0;
        for (int a = 0; a < m; a++) {
            while (p < n && s.charAt(p) != t.charAt(a)) p++;
            if (p == n) break;
            pre[count++] = p;
            p++;
        }

        // suf[b] is the latest position in s where t[b:] can start, or -2 if it cannot fit at all.
        int[] suf = new int[m + 1];
        Arrays.fill(suf, -2);
        suf[m] = n;
        p = n - 1;
        for (int b = m - 1; b >= 0; b--) {
            while (p >= 0 && s.charAt(p) != t.charAt(b)) p--;
            if (p < 0) break;
            suf[b] = p;
            p--;
        }

        // Keep t[:a] and t[b:], delete t[a:b]. Both a and the smallest valid b only move right.
        int best = m, b = 0;
        for (int a = 0; a < count; a++) {
            b = Math.max(b, a);
            while (suf[b] <= pre[a]) b++;
            best = Math.min(best, b - a);
        }
        return best;
    }
}
