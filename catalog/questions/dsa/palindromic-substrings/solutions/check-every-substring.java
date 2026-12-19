class Solution {
    public int countSubstrings(String s) {
        int n = s.length();
        int total = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                // Walk in from both ends while the two letters match.
                int lo = start, hi = end;
                while (lo < hi && s.charAt(lo) == s.charAt(hi)) {
                    lo++;
                    hi--;
                }
                if (lo >= hi) {
                    total++;
                }
            }
        }
        return total;
    }
}
