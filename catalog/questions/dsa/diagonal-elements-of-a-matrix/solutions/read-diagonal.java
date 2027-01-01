class Solution {
    public int[] diagonalElements(int[][] grid) {
        int rows = grid.length;
        int cols = grid[0].length;
        int size = Math.min(rows, cols);
        int[] out = new int[size];
        for (int i = 0; i < size; i++) out[i] = grid[i][i];
        return out;
    }
}
