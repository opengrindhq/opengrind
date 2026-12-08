class Solution {
    public int[] diagonalElements(int[][] grid) {
        int size = Math.min(grid.length, grid[0].length);
        int[] out = new int[size];
        for (int i = 0; i < size; i++) out[i] = grid[i][i];
        return out;
    }
}
