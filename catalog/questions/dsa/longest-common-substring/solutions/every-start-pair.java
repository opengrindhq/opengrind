class Solution {
    public int longestCommonSubstring(String str1, String str2) {
        int n = str1.length(), m = str2.length();
        int best = 0;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < m; j++) {
                int k = 0;  // letters matched side by side from i and j
                while (i + k < n && j + k < m && str1.charAt(i + k) == str2.charAt(j + k)) {
                    k++;
                }
                best = Math.max(best, k);
            }
        }
        return best;
    }
}
