class Solution {
    public void solve(char[][] board) {
        int m = board.length, n = board[0].length;
        List<int[]> cells = new ArrayList<>();
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (board[r][c] == 'O') cells.add(new int[] {r, c});
            }
        }
        int[][] steps = {{1, 0}, {-1, 0}, {0, 1}, {0, -1}};
        for (int[] cell : cells) {
            int r = cell[0], c = cell[1];
            if (board[r][c] != 'O') continue; // Captured already, with an earlier cell of its region.
            // Search the region of this cell. Reaching the edge means it is not enclosed.
            // A cell is kept as one number, row * n + column.
            Set<Integer> seen = new HashSet<>();
            seen.add(r * n + c);
            Deque<int[]> stack = new ArrayDeque<>();
            stack.push(new int[] {r, c});
            boolean touchesEdge = false;
            while (!stack.isEmpty()) {
                int[] taken = stack.pop();
                int y = taken[0], x = taken[1];
                if (y == 0 || y == m - 1 || x == 0 || x == n - 1) {
                    touchesEdge = true;
                    break;
                }
                for (int[] step : steps) {
                    int ny = y + step[0], nx = x + step[1];
                    if (board[ny][nx] == 'O' && seen.add(ny * n + nx)) {
                        stack.push(new int[] {ny, nx});
                    }
                }
            }
            if (!touchesEdge) {
                for (int key : seen) board[key / n][key % n] = 'X';
            }
        }
    }
}
