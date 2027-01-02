class Solution {
    public String subStrHash(String s, int power, int modulo, int k, int hashValue) {
        int start = s.length() - k;
        // Hash the last window in full, from its last letter back to its first.
        long h = 0;
        for (int t = k - 1; t >= 0; t--) h = (h * power + value(s, start + t)) % modulo;
        // Weight of a window's last letter, the one that leaves when the window moves left.
        long top = 1;
        for (int t = 1; t < k; t++) top = top * power % modulo;
        int found = -1;
        for (int i = start; i >= 0; i--) {
            if (i < start) {
                int leaving = i + k;
                long lost = value(s, leaving), gained = value(s, i);
                long share = lost * top % modulo;
                long kept = (h - share + modulo) % modulo;  // h - share can be below zero
                long rolled = kept * power + gained;
                h = rolled % modulo;
            }
            if (h == hashValue) found = i;  // a later match starts further left, so it replaces this one
        }
        return found >= 0 ? s.substring(found, found + k) : "";
    }

    private static long value(String s, int i) {
        return s.charAt(i) - 'a' + 1;
    }
}
