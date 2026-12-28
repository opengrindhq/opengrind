class Solution {
    public int[] simulateAnt(int[][] mat, int startRow, int startCol, int moves) {
        int n = mat.length;
        int[][] grid = new int[n][];
        for (int i = 0; i < n; i++) grid[i] = mat[i].clone();
        // Facing 0 is east; each right turn adds one, so 1 is south, 2 west, 3 north.
        int[] dr = {0, 1, 0, -1};
        int[] dc = {1, 0, -1, 0};
        int row = startRow, col = startCol, facing = 0;
        for (int step = 0; step < moves; step++) {
            int value = grid[row][col];
            if (value == 1) facing = (facing + 1) % 4;
            else facing = (facing + 3) % 4;
            grid[row][col] ^= 1;  // flip the cell the ant is about to leave
            row += dr[facing];
            col += dc[facing];
            if (row < 0 || row >= n || col < 0 || col >= n) return new int[]{-1, -1};
        }
        return new int[]{row, col};
    }
}
