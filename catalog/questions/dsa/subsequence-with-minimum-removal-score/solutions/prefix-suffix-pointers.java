class Solution {
    public int minimumScore(String s, String t) {
        int n = s.length(), m = t.length();

        // pre[a] is the earliest position in s where the first a characters of t can end.
        int[] pre = new int[m + 1];
        int count = 1;
        pre[0] = -1;
        int p = 0;
        for (int i = 0; i < m; i++) {
            while (p < n && s.charAt(p) != t.charAt(i)) p++;
            if (p == n) break;
            pre[count++] = p;
            p++;
        }

        // suf[b] is the latest position in s where t[b:] can start, or -2 if it cannot fit at all.
        int[] suf = new int[m + 1];
        Arrays.fill(suf, -2);
        suf[m] = n;
        int q = n - 1;
        for (int j = m - 1; j >= 0; j--) {
            while (q >= 0 && s.charAt(q) != t.charAt(j)) q--;
            if (q < 0) break;
            suf[j] = q;
            q--;
        }

        // Keep t[:a] and t[b:], delete t[a:b]. Both a and the smallest valid b only move right.
        int best = m, b = 0;
        for (int a = 0; a < count; a++) {
            int end = pre[a];
            b = Math.max(b, a);
            int start = suf[b];
            while (start <= end) {
                b++;
                start = suf[b];
            }
            int gap = b - a;
            best = Math.min(best, gap);
        }
        return best;
    }
}
