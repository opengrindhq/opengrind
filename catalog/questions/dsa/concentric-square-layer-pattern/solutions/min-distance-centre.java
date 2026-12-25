class Solution {
    public int[][] magicalPattern(int n) {
        int size = 2 * n - 1, mid = n - 1;
        int[][] grid = new int[size][size];
        for (int i = 0; i < size; i++) {
            int rowDist = Math.abs(i - mid);
            for (int j = 0; j < size; j++) {
                int colDist = Math.abs(j - mid);
                grid[i][j] = Math.min(rowDist, colDist) + 1;
            }
        }
        return grid;
    }
}
