class Solution {
    public long validSubstringCount(String word1, String word2) {
        int[] need = new int[26];
        int[] have = new int[26];
        for (int i = 0; i < word2.length(); i++) need[word2.charAt(i) - 'a']++;
        int missing = word2.length();
        int n = word1.length();
        long total = 0;
        int right = 0;
        for (int left = 0; left < n; left++) {
            while (right < n && missing > 0) {
                int c = word1.charAt(right) - 'a';
                if (have[c] < need[c]) missing--;
                have[c]++;
                right++;
            }
            if (missing == 0) total += n - right + 1;
            int c = word1.charAt(left) - 'a';
            have[c]--;
            if (have[c] < need[c]) missing++;
        }
        return total;
    }
}
