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
                int entering = word1.charAt(right) - 'a';
                if (have[entering] < need[entering]) missing--;
                have[entering]++;
                right++;
            }
            if (missing == 0) {
                int first = right - 1;  // the first end that works from left; every later end works too
                int works = n - first;
                total += works;
            }
            int leaving = word1.charAt(left) - 'a';
            have[leaving]--;
            if (have[leaving] < need[leaving]) missing++;
        }
        return total;
    }
}
