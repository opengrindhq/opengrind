class Solution {
    public int minFlips(int[][] mat) {
        int m = mat.length, n = mat[0].length;
        int cells = m * n;
        // Cell k is bit k, worth 2^k. effect[k] adds up the bits of every cell that pressing cell k flips.
        long[] effect = new long[cells];
        int[] di = {0, 1, -1, 0, 0};
        int[] dj = {0, 0, 0, 1, -1};
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                int cell = i * n + j;
                long bits = 0;
                for (int d = 0; d < 5; d++) {
                    int r = i + di[d], c = j + dj[d];
                    if (r >= 0 && r < m && c >= 0 && c < n) bits |= 1L << (r * n + c);
                }
                effect[cell] = bits;
            }
        }
        // The 1s of the grid as one number, in the same bits.
        long ones = 0;
        for (int i = 0; i < m; i++)
            for (int j = 0; j < n; j++)
                if (mat[i][j] == 1) ones |= 1L << (i * n + j);
        int best = -1;
        // Two presses on one cell cancel out, so a cell is pressed once or not at all.
        // Each number below 2^cells is one set of cells to press.
        for (long presses = 0; presses < (1L << cells); presses++) {
            long flipped = 0;
            int count = 0;
            for (int k = 0; k < cells; k++) {
                if ((presses >> k & 1) == 1) {
                    flipped ^= effect[k];
                    count++;
                }
            }
            // The set works when the cells it changes are exactly the 1s.
            if (flipped == ones && (best == -1 || count < best)) best = count;
        }
        return best;
    }
}
