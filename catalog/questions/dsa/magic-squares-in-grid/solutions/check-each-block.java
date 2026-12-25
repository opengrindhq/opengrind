class Solution {
    public int numMagicSquaresInside(int[][] grid) {
        int rows = grid.length, cols = grid[0].length, count = 0;
        int[] oneToNine = {1, 2, 3, 4, 5, 6, 7, 8, 9};
        for (int r = 0; r + 3 <= rows; r++) {
            for (int c = 0; c + 3 <= cols; c++) {
                int[] cells = new int[9];
                int[] lines = new int[8];
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                        cells[3 * i + j] = grid[r + i][c + j];
                Arrays.sort(cells);
                if (!Arrays.equals(cells, oneToNine)) continue;
                // With 1 to 9 each used once, every line of a magic square adds to 15.
                for (int i = 0; i < 3; i++)
                    lines[i] = grid[r + i][c] + grid[r + i][c + 1] + grid[r + i][c + 2];
                for (int j = 0; j < 3; j++)
                    lines[3 + j] = grid[r][c + j] + grid[r + 1][c + j] + grid[r + 2][c + j];
                lines[6] = grid[r][c] + grid[r + 1][c + 1] + grid[r + 2][c + 2];
                lines[7] = grid[r][c + 2] + grid[r + 1][c + 1] + grid[r + 2][c];
                boolean magic = true;
                for (int total : lines)
                    if (total != 15) magic = false;
                if (magic) count++;
            }
        }
        return count;
    }
}
