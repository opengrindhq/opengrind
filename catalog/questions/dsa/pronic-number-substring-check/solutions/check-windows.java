class Solution {
    public boolean hasPronicSubstring(String s) {
        int n = s.length();
        for (int start = 0; start < n; start++) {
            long value = 0;
            for (int end = start; end < Math.min(n, start + 9); end++) {
                int digit = s.charAt(end) - '0';
                value = value * 10 + digit;
                if (value == 0) continue;
                long m = 4 * value + 1;
                long root = Math.round(Math.sqrt(m));
                long square = root * root;
                if (square == m) return true;  // a full square only when value is N * (N + 1)
            }
        }
        return false;
    }
}
