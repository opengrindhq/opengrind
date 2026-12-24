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
        int i = 0;
        while (i < n) {
            char a = s.charAt(i), b = t.charAt(i);
            if (a != b) break;
            i++;
        }
        // s is a prefix of t: one edit only if t has one extra character at the end.
        if (i == n) return m == n + 1;
        // Same length: skip the mismatch in both. Otherwise skip it in the longer string only.
        int ps = (n == m) ? i + 1 : i;
        for (int pt = i + 1; ps < n; ps++, pt++) {
            char c = s.charAt(ps), d = t.charAt(pt);
            if (c != d) return false;
        }
        return true;
    }
}
