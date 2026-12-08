class Solution {
    public int maximumLength(String s) {
        int n = s.length();
        // counts[letter][k]: places where a piece of k copies of that letter starts, summed over every stretch of it.
        int[][] counts = new int[26][n + 1];
        int start = 0;
        while (start < n) {
            int end = start;
            while (end < n && s.charAt(end) == s.charAt(start)) end++;
            int block = end - start;
            int[] table = counts[s.charAt(start) - 'a'];
            // A stretch of length `block` holds block - k + 1 pieces of length k, overlaps included.
            for (int k = 1; k <= block; k++) table[k] += block - k + 1;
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
