class Solution {
    public long wonderfulSubstrings(String word) {
        long count = 0;
        int n = word.length();
        for (int start = 0; start < n; start++) {
            int odd = 0; // one bit per letter: 1 when its count in the substring is odd
            for (int end = start; end < n; end++) {
                odd ^= 1 << (word.charAt(end) - 'a');
                // Removing the lowest 1 leaves nothing when at most one letter is odd.
                if ((odd & (odd - 1)) == 0) {
                    count++;
                }
            }
        }
        return count;
    }
}
