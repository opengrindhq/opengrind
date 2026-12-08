class Solution {
    public boolean hasPronicSubstring(String s) {
        int n = s.length();
        for (int start = 0; start < n; start++) {
            long value = 0;
            for (int end = start; end < Math.min(n, start + 9); end++) {
                value = value * 10 + (s.charAt(end) - '0');
                if (value == 0) continue;
                long m = 4 * value + 1;
                long root = Math.round(Math.sqrt(m));
                if (root * root == m) return true;
            }
        }
        return false;
    }
}
