class Solution {
    public int minPieces(String s, int frame) {
        int n = s.length();
        final int INF = 1000000000;
        int[] best = new int[n + 1]; // best[i]: the fewest pieces that cover the first i characters
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int i = 1; i <= n; i++) {
            int last = i - 1; // the piece's last character
            int earliest = Math.max(0, i - frame); // any earlier start makes the piece too long
            int latest = -1; // the latest start that puts an equal pair in the piece
            for (int start = last; start >= earliest; start--) {
                if (latest < 0 && start < last && s.charAt(start) == s.charAt(start + 1)) latest = start;
                if (latest >= 0 && best[start] + 1 < best[i]) best[i] = best[start] + 1;
            }
        }
        return best[n] == INF ? -1 : best[n];
    }
}
