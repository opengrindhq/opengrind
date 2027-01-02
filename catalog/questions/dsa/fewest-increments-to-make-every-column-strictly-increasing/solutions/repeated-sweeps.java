class Solution {
    public int minimumOperations(int[][] grid) {
        int[][] cells = new int[grid.length][];
        for (int row = 0; row < grid.length; row++) cells[row] = grid[row].clone();
        int total = 0;
        while (true) {
            int raised = 0;  // cells this sweep adds 1 to
            for (int row = 1; row < cells.length; row++) {
                for (int col = 0; col < cells[0].length; col++) {
                    if (cells[row][col] <= cells[row - 1][col]) {
                        cells[row][col]++;
                        raised++;
                    }
                }
            }
            total += raised;
            if (raised == 0) return total;
        }
    }
}
