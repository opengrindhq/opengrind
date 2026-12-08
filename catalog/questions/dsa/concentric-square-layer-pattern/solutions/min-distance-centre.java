class Solution {
    public int[][] magicalPattern(int n) {
        int size = 2 * n - 1, c = n - 1;
        int[][] grid = new int[size][size];
        for (int i = 0; i < size; i++)
            for (int j = 0; j < size; j++)
                grid[i][j] = Math.min(Math.abs(i - c), Math.abs(j - c)) + 1;
        return grid;
    }
}
