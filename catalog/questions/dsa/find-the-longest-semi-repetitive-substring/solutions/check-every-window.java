class Solution {
    public int longestSemiRepetitiveSubstring(String s) {
        int n = s.length();
        int best = 1;
        for (int start = 0; start < n; start++) {
            int length = 0;  // the longest allowed window from this start
            for (int end = start; end < n; end++) {
                int repeats = 0;
                for (int k = start + 1; k <= end; k++) {
                    if (s.charAt(k) == s.charAt(k - 1)) {
                        repeats++;
                    }
                }
                if (repeats <= 1) {
                    length = end - start + 1;
                }
            }
            best = Math.max(best, length);
        }
        return best;
    }
}
