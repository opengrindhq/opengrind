class Solution {
    public int maxSegments(int n, int x, int y, int z) {
        int[] pieces = {x, y, z};
        return mostPieces(n, pieces);
    }

    // Most pieces that use up exactly `rest`, or -1 if it can't be cut exactly.
    private int mostPieces(int rest, int[] pieces) {
        if (rest == 0) {
            return 0;
        }
        int most = -1;
        for (int piece : pieces) {
            if (piece <= rest) {
                int left = rest - piece;
                int after = mostPieces(left, pieces);  // pieces in what is left
                if (after >= 0) {
                    int count = after + 1;
                    most = Math.max(most, count);
                }
            }
        }
        return most;
    }
}
