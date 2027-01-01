class Solution {
    public long validSubstringCount(String word1, String word2) {
        int[] need = new int[26];
        for (int i = 0; i < word2.length(); i++) need[word2.charAt(i) - 'a']++;
        int n = word1.length();
        long total = 0;
        for (int start = 0; start < n; start++) {
            int[] have = new int[26];  // the letters of word1[start..end]
            int missing = word2.length();
            int found = 0;
            for (int end = start; end < n; end++) {
                int ch = word1.charAt(end) - 'a';
                if (have[ch] < need[ch]) missing--;
                have[ch]++;
                if (missing == 0) found++;
            }
            total += found;
        }
        return total;
    }
}
