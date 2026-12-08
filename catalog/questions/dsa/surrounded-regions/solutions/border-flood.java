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
            for (int[] step : steps) {
                int nr = cell[0] + step[0], nc = cell[1] + step[1];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && board[nr][nc] == 'O') {
                    board[nr][nc] = '#';
                    stack.push(new int[] {nr, nc});
                }
            }
        }
        // Unmarked O cells are enclosed; marked ones touch the edge and go back to O.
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
