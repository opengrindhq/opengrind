class Solution {
    public boolean oneEditDistance(String s, String t) {
        int n = s.length(), m = t.length();
        if (Math.abs(n - m) > 1) return false;
        if (n > m) {
            String tmp = s;
            s = t;
            t = tmp;
            int len = n;
            n = m;
            m = len;
        }
        if (n == m) {
            // Try each position k as the one replacement: every other position must match.
            for (int k = 0; k < n; k++) {
                int x = 0;
                while (x < n && (x == k || s.charAt(x) == t.charAt(x))) x++;
                if (x == n && s.charAt(k) != t.charAt(k)) return true;
            }
            return false;
        }
        // t has one extra character: try dropping each one, and compare what is kept with s.
        for (int k = 0; k < m; k++) {
            int x = 0;
            while (x < n) {
                char kept = x < k ? t.charAt(x) : t.charAt(x + 1);
                if (kept != s.charAt(x)) break;
                x++;
            }
            if (x == n) return true;
        }
        return false;
    }
}
