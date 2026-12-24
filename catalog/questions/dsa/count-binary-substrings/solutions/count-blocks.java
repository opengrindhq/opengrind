class Solution {
    public int countBinarySubstrings(String s) {
        int prev = 0;  // length of the block before the current one
        int cur = 0;   // length of the current block
        int total = 0;
        for (int i = 0; i < s.length(); i++) {
            cur++;
            if (i + 1 == s.length() || s.charAt(i + 1) != s.charAt(i)) {
                int shorter = Math.min(prev, cur);
                total += shorter;
                prev = cur;
                cur = 0;
            }
        }
        return total;
    }
}
