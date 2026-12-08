class Solution {
    public int longestSubstring(String s, int k) {
        int[] counts = new int[26];
        for (char c : s.toCharArray()) counts[c - 'a']++;
        for (int i = 0; i < 26; i++) {
            if (counts[i] > 0 && counts[i] < k) {
                int best = 0;
                for (String piece : s.split(String.valueOf((char) ('a' + i)), -1)) {
                    best = Math.max(best, longestSubstring(piece, k));
                }
                return best;
            }
        }
        return s.length();
    }
}
