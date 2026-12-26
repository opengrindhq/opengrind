class Solution {
    public int longestRepeatingSubstring(String s) {
        int n = s.length();
        int best = 0;
        int[] nextRow = new int[n + 1];
        for (int i = n - 1; i >= 0; i--) {
            int[] cur = new int[n + 1];
            for (int j = i + 1; j < n; j++) {
                // How far the starts one letter later match.
                int before = nextRow[j + 1];
                if (s.charAt(i) == s.charAt(j)) {
                    cur[j] = before + 1;
                    best = Math.max(best, cur[j]);
                }
            }
            nextRow = cur;
        }
        return best;
    }
}
