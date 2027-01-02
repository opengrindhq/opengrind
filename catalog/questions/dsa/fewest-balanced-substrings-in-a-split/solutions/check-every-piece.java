class Solution {
    public int fewestBalancedPieces(String s) {
        int n = s.length();
        // best[end] is the fewest balanced pieces for the first `end` letters. Single letters always work.
        int[] best = new int[n + 1];
        Arrays.fill(best, n);
        best[0] = 0;
        for (int end = 1; end <= n; end++) {
            for (int start = 0; start < end; start++) {
                // Count the letters of the last piece, from start up to, not including, end, from scratch.
                int[] counts = new int[26];
                for (int i = start; i < end; i++) counts[s.charAt(i) - 'a']++;
                int least = n;
                int most = 0;
                for (int count : counts) {
                    if (count > 0) least = Math.min(least, count);
                    most = Math.max(most, count);
                }
                if (least == most) {
                    int pieces = best[start] + 1;
                    best[end] = Math.min(best[end], pieces);
                }
            }
        }
        return best[n];
    }
}
