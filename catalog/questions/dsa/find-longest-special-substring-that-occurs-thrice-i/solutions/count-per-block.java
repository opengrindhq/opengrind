class Solution {
    public int maximumLength(String s) {
        int n = s.length();
        // counts[letter][k]: copies of the piece of length k made of that letter, added up over every stretch of it.
        int[][] counts = new int[26][n + 1];
        int start = 0;
        while (start < n) {
            int end = start;
            while (end < n && s.charAt(end) == s.charAt(start)) end++;
            int stretch = end - start;
            int[] table = counts[s.charAt(start) - 'a'];
            // A stretch holds stretch - k + 1 copies of the piece of length k, overlaps included.
            for (int k = 1; k <= stretch; k++) {
                int copies = stretch - k + 1;
                table[k] += copies;
            }
            start = end;
        }
        int best = -1;
        for (int[] table : counts) {
            for (int k = n; k >= 1; k--) {
                if (table[k] >= 3) {
                    best = Math.max(best, k);
                    break;
                }
            }
        }
        return best;
    }
}
