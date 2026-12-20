class Solution {
    public int characterReplacement(String s, int k) {
        int n = s.length();
        int best = 0;
        for (int start = 0; start < n; start++) {
            int[] count = new int[26];
            int top = 0;
            for (int end = start; end < n; end++) {
                int c = s.charAt(end) - 'A';
                count[c]++;
                top = Math.max(top, count[c]);
                int size = end - start + 1;
                int changes = size - top;  // letters to change so the piece is one letter
                if (changes > k) {
                    break;
                }
                best = Math.max(best, size);
            }
        }
        return best;
    }
}
