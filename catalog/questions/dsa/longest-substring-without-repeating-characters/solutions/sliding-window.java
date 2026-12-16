class Solution {
    public int lengthOfLongestSubstring(String s) {
        int[] lastSeen = new int[65536];
        java.util.Arrays.fill(lastSeen, -1);
        int best = 0, left = 0;
        for (int right = 0; right < s.length(); right++) {
            char ch = s.charAt(right);
            int old = lastSeen[ch]; // where this character was last, or -1 if it is new
            if (old >= left) {
                left = old + 1;
            }
            lastSeen[ch] = right;
            int length = right - left + 1;
            best = Math.max(best, length);
        }
        return best;
    }
}
