class Solution {
    public String minWindowSubsequence(String s1, String s2) {
        int n = s1.length(), m = s2.length();
        int shortest = -1, begin = -1;  // length and start of the best piece, or -1 if none yet
        for (int start = 0; start < n; start++) {
            if (s1.charAt(start) != s2.charAt(0)) continue;
            int j = 0;  // how many letters of s2 are matched
            for (int k = start; k < n; k++) {
                if (s1.charAt(k) != s2.charAt(j)) continue;
                j++;
                if (j == m) {
                    int length = k - start + 1;
                    // Starts only move right, so on a tie the piece we have is the leftmost.
                    if (shortest < 0 || length < shortest) {
                        shortest = length;
                        begin = start;
                    }
                    break;
                }
            }
        }
        return shortest < 0 ? "" : s1.substring(begin, begin + shortest);
    }
}
