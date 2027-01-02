class Solution {
    public int fewestBalancedPieces(String s) {
        int n = s.length();
        // best[end] is the fewest balanced pieces for the first `end` letters. Single letters always work.
        int[] best = new int[n + 1];
        Arrays.fill(best, n);
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            int[] counts = new int[26];
            int distinct = 0;
            int most = 0;
            // The piece is the letters from start up to, not including, end. Each pass adds one letter to it.
            for (int end = start + 1; end <= n; end++) {
                int letter = s.charAt(end - 1) - 'a';
                if (counts[letter] == 0) distinct++;
                counts[letter]++;
                most = Math.max(most, counts[letter]);
                int length = end - start;
                // The piece is balanced when all `distinct` letters appear `most` times.
                int full = distinct * most;
                if (full == length) {
                    int pieces = best[start] + 1;
                    best[end] = Math.min(best[end], pieces);
                }
            }
        }
        return best[n];
    }
}
