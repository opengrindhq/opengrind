class Solution {
    public int largestMagicSquare(int[][] grid) {
        int m = grid.length, n = grid[0].length;
        for (int side = Math.min(m, n); side >= 2; side--) {
            for (int top = 0; top + side <= m; top++) {
                for (int left = 0; left + side <= n; left++) {
                    int[] rowTotals = new int[side];
                    int[] colTotals = new int[side];
                    int[] diagonals = new int[2];
                    for (int r = 0; r < side; r++) {
                        for (int c = 0; c < side; c++) {
                            int value = grid[top + r][left + c];
                            rowTotals[r] += value;
                            colTotals[c] += value;
                        }
                        diagonals[0] += grid[top + r][left + r];
                        diagonals[1] += grid[top + r][left + side - 1 - r];
                    }
                    int target = rowTotals[0];
                    boolean ok = diagonals[0] == target && diagonals[1] == target;
                    for (int t = 0; t < side; t++) {
                        ok = ok && rowTotals[t] == target && colTotals[t] == target;
                    }
                    if (ok) return side;
                }
            }
        }
        return 1;
    }
}
