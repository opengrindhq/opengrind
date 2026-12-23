class Solution {
    public String shortestPalindrome(String s) {
        int n = s.length();
        for (int k = n; k >= 0; k--) {
            int lo = 0, hi = k - 1;
            while (lo < hi && s.charAt(lo) == s.charAt(hi)) {
                lo++;
                hi--;
            }
            if (lo >= hi) {
                return new StringBuilder(s.substring(k)).reverse().toString() + s;
            }
        }
        return s;
    }
}
