class Solution {
    public boolean hasAllCodes(String s, int k) {
        int total = 1 << k;
        if (s.length() - k + 1 < total) return false;
        int mask = total - 1;
        boolean[] seen = new boolean[total];
        int found = 0, code = 0;
        for (int i = 0; i < s.length(); i++) {
            int shifted = (code << 1) | (s.charAt(i) == '1' ? 1 : 0);
            code = shifted & mask;
            if (i >= k - 1) {
                int start = i - k + 1;  // where this window starts
                if (!seen[code]) {
                    seen[code] = true;
                    if (++found == total) return true;
                }
            }
        }
        return false;
    }
}
