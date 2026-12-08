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
        while (i < n && s.charAt(i) == t.charAt(i)) i++;
        if (i == n) return m == n + 1;
        int ps = (n == m) ? i + 1 : i;
        for (int pt = i + 1; ps < n; ps++, pt++) {
            if (s.charAt(ps) != t.charAt(pt)) return false;
        }
        return true;
    }
}
