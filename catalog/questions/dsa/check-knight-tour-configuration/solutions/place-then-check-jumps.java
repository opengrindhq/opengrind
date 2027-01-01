class Solution {
    public boolean checkValidGrid(int[][] grid) {
        int n = grid.length;
        int[][] square = new int[n * n][];  // square[step] is {row, col} where that step happened
        for (int row = 0; row < n; row++) {
            for (int col = 0; col < n; col++) {
                square[grid[row][col]] = new int[] {row, col};
            }
        }
        int[] start = square[0];
        if (start[0] != 0 || start[1] != 0) return false;
        for (int step = 0; step < n * n - 1; step++) {
            int nextStep = step + 1;
            int rowGap = Math.abs(square[step][0] - square[nextStep][0]);
            int colGap = Math.abs(square[step][1] - square[nextStep][1]);
            if (Math.min(rowGap, colGap) != 1 || Math.max(rowGap, colGap) != 2) return false;
        }
        return true;
    }
}
