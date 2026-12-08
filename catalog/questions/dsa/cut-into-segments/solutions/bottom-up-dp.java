class Solution {
    public int maxSegments(int n, int x, int y, int z) {
        int[] best = new int[n + 1];
        Arrays.fill(best, -1);
        best[0] = 0;
        int[] pieces = {x, y, z};
        for (int len = 1; len <= n; len++) {
            for (int piece : pieces) {
                if (piece <= len && best[len - piece] >= 0) {
                    best[len] = Math.max(best[len], best[len - piece] + 1);
                }
            }
        }
        return best[n];
    }
}
