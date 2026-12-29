class Solution {
    public int maxSegments(int n, int x, int y, int z) {
        int[] best = new int[n + 1];
        Arrays.fill(best, -1);  // -1 marks a length that can't be cut exactly
        best[0] = 0;
        int[] pieces = {x, y, z};
        for (int length = 1; length <= n; length++) {
            int most = -1;
            for (int piece : pieces) {
                if (piece <= length) {
                    int left = length - piece;
                    if (best[left] >= 0) {
                        most = Math.max(most, best[left] + 1);
                    }
                }
            }
            best[length] = most;
        }
        return best[n];
    }
}
