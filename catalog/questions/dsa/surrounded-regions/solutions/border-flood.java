class Solution {
    public void solve(char[][] board) {
        int m = board.length, n = board[0].length;
        // Mark, with a temporary symbol, every O that can reach the edge.
        Deque<int[]> stack = new ArrayDeque<>();
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                boolean onEdge = r == 0 || r == m - 1 || c == 0 || c == n - 1;
                if (onEdge && board[r][c] == 'O') {
                    board[r][c] = '#';
                    stack.push(new int[] {r, c});
                }
            }
        }
        int[][] steps = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        while (!stack.isEmpty()) {
            int[] cell = stack.pop();
            int y = cell[0], x = cell[1];
            // An O on one of its four sides with no mark yet can reach the edge through this cell.
            for (int[] step : steps) {
                int ny = y + step[0], nx = x + step[1];
                if (ny >= 0 && ny < m && nx >= 0 && nx < n && board[ny][nx] == 'O') {
                    board[ny][nx] = '#';
                    stack.push(new int[] {ny, nx});
                }
            }
        }
        // Unmarked O cells are enclosed; marked ones can reach the edge and go back to O.
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (board[r][c] == 'O') {
                    board[r][c] = 'X';
                } else if (board[r][c] == '#') {
                    board[r][c] = 'O';
                }
            }
        }
    }
}
