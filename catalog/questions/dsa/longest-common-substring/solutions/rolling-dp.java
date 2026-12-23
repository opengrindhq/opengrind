class Solution {
    public int longestCommonSubstring(String str1, String str2) {
        int n = str1.length(), m = str2.length();
        int best = 0;
        // prev[j]: the length of the shared run ending at letter i - 1 of str1 and letter j of str2.
        int[] prev = new int[m + 1];
        for (int i = 1; i <= n; i++) {
            char a = str1.charAt(i - 1);
            int[] cur = new int[m + 1];
            for (int j = 1; j <= m; j++) {
                char b = str2.charAt(j - 1);
                int before = prev[j - 1];  // the run ending one letter earlier in both strings
                if (a == b) {
                    cur[j] = before + 1;
                    best = Math.max(best, cur[j]);
                } else {
                    cur[j] = 0;  // no shared run ends at two different letters
                }
            }
            prev = cur;
        }
        return best;
    }
}
