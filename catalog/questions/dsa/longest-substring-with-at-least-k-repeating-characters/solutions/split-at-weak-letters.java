class Solution {
    public int longestSubstring(String s, int k) {
        int[] counts = new int[26];
        for (char ch : s.toCharArray()) counts[ch - 'a']++;
        for (int i = 0; i < 26; i++) {
            if (counts[i] > 0 && counts[i] < k) {
                // No valid substring can contain this letter, so cut the string at every copy of it.
                String weak = String.valueOf((char) ('a' + i));
                int best = 0;
                for (String piece : s.split(weak, -1)) {
                    best = Math.max(best, longestSubstring(piece, k));
                }
                return best;
            }
        }
        return s.length();
    }
}
