class Solution {
    public int numMagicSquaresInside(int[][] grid) {
        int rows = grid.length, cols = grid[0].length, count = 0;
        for (int r = 0; r + 3 <= rows; r++) {
            for (int c = 0; c + 3 <= cols; c++) {
                int[] cells = new int[9];
                int k = 0;
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                        cells[k++] = grid[r + i][c + j];
                Arrays.sort(cells);
                boolean distinct = true;
                for (int t = 0; t < 9; t++)
                    if (cells[t] != t + 1) distinct = false;
                if (!distinct) continue;
                boolean magic = true;
                for (int i = 0; i < 3; i++) {
                    int rowSum = grid[r + i][c] + grid[r + i][c + 1] + grid[r + i][c + 2];
                    int colSum = grid[r][c + i] + grid[r + 1][c + i] + grid[r + 2][c + i];
                    if (rowSum != 15 || colSum != 15) magic = false;
                }
                int d1 = grid[r][c] + grid[r + 1][c + 1] + grid[r + 2][c + 2];
                int d2 = grid[r][c + 2] + grid[r + 1][c + 1] + grid[r + 2][c];
                if (d1 != 15 || d2 != 15) magic = false;
                if (magic) count++;
            }
        }
        return count;
    }
}
