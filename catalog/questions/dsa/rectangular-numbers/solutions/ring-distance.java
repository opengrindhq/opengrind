class Solution {
    public int[][] buildPattern(int n) {
        int size = 2 * n - 1;
        int[][] grid = new int[size][size];
        for (int i = 0; i < size; i++) {
            for (int j = 0; j < size; j++) {
                int steps = Math.min(Math.min(i, j), Math.min(size - 1 - i, size - 1 - j));
                grid[i][j] = n - steps;
            }
        }
        return grid;
    }
}
