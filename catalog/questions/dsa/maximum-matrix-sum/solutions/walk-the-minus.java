class Solution {
    public long maxMatrixSum(int[][] matrix) {
        int n = matrix.length;
        int[][] grid = new int[n][];
        // One path through every cell: along a row, down, and back along the next. Each cell touches the next one.
        int[][] path = new int[n * n][];
        for (int i = 0; i < n; i++) {
            grid[i] = matrix[i].clone();
            for (int j = 0; j < n; j++) {
                path[i * n + j] = new int[] {i, i % 2 == 0 ? j : n - 1 - j};
            }
        }

        // Walk the path and push every minus sign ahead of us. Two that meet cancel out.
        int r = path[0][0], c = path[0][1];
        for (int k = 1; k < path.length; k++) {
            int nextR = path[k][0], nextC = path[k][1];
            int here = grid[r][c];
            int ahead = grid[nextR][nextC];
            if (here < 0) {
                grid[r][c] = -here;
                grid[nextR][nextC] = -ahead;
            }
            r = nextR;
            c = nextC;
        }

        long total = 0;
        for (int[] row : grid) {
            for (int x : row) {
                total += x;
            }
        }
        if (grid[r][c] >= 0) {
            return total;
        }

        // One minus sign is left, on the last cell. Carry it back over every cell, and write down the total on each.
        long[][] totals = new long[n][n];
        totals[r][c] = total;
        long best = total;
        for (int k = path.length - 1; k > 0; k--) {
            int fromR = path[k][0], fromC = path[k][1];
            int toR = path[k - 1][0], toC = path[k - 1][1];
            int here = grid[fromR][fromC];
            int ahead = grid[toR][toC];
            grid[fromR][fromC] = -here;
            grid[toR][toC] = -ahead;
            total -= 2L * (here + ahead);
            totals[toR][toC] = total;
            best = Math.max(best, total);
        }
        return best;
    }
}
