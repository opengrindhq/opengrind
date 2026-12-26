class Solution {
    public int findTheLongestSubstring(String s) {
        int best = 0;
        for (int start = 0; start < s.length(); start++) {
            int state = 0; // one bit per vowel: 1 when its count in this substring is odd
            for (int end = start; end < s.length(); end++) {
                state ^= bitOf(s.charAt(end));
                int length = end - start + 1;
                if (state == 0) best = Math.max(best, length);
            }
        }
        return best;
    }

    // A consonant has no bit, so it changes nothing.
    private int bitOf(char letter) {
        return letter == 'a' ? 1 : letter == 'e' ? 2 : letter == 'i' ? 4 : letter == 'o' ? 8 : letter == 'u' ? 16 : 0;
    }
}
