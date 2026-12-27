import java.util.ArrayDeque;
import java.util.Queue;

class Solution {
    public int[] hitBricks(int[][] grid, int[][] hits) {
        int rows = grid.length, cols = grid[0].length;
        int[][] board = new int[rows][];
        for (int r = 0; r < rows; r++) {
            board[r] = grid[r].clone();
        }
        int[] result = new int[hits.length];
        int[][] around = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        for (int i = 0; i < hits.length; i++) {
            int r = hits[i][0], c = hits[i][1];
            if (board[r][c] == 0) {
                continue;
            }
            board[r][c] = 0;

            // Search from every brick in the top row. What the search reaches is held.
            boolean[][] held = new boolean[rows][cols];
            Queue<int[]> queue = new ArrayDeque<>();
            for (int col = 0; col < cols; col++) {
                if (board[0][col] == 1) {
                    held[0][col] = true;
                    queue.add(new int[] {0, col});
                }
            }
            while (!queue.isEmpty()) {
                int[] at = queue.poll();
                for (int[] d : around) {
                    int nx = at[0] + d[0], ny = at[1] + d[1];
                    if (nx >= 0 && nx < rows && ny >= 0 && ny < cols && board[nx][ny] == 1 && !held[nx][ny]) {
                        held[nx][ny] = true;
                        queue.add(new int[] {nx, ny});
                    }
                }
            }

            // Every other brick falls, and leaves the board.
            int fallen = 0;
            for (int x = 0; x < rows; x++) {
                for (int y = 0; y < cols; y++) {
                    if (board[x][y] == 1 && !held[x][y]) {
                        board[x][y] = 0;
                        fallen++;
                    }
                }
            }
            result[i] = fallen;
        }
        return result;
    }
}
