class Solution {
    public char[][] updateBoard(char[][] board, int[] click) {
        int m = board.length, n = board[0].length;
        int[][] steps = {{-1, -1}, {-1, 0}, {-1, 1}, {0, -1}, {0, 1}, {1, -1}, {1, 0}, {1, 1}};
        if (board[click[0]][click[1]] == 'M') {
            board[click[0]][click[1]] = 'X';
            return board;
        }
        Deque<int[]> todo = new ArrayDeque<>();
        todo.add(new int[] {click[0], click[1]});
        while (!todo.isEmpty()) {
            int[] cell = todo.poll();
            int r = cell[0], c = cell[1];
            if (board[r][c] != 'E') continue;  // already opened through another blank
            int mines = 0;
            for (int[] s : steps) {
                int nr = r + s[0], nc = c + s[1];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && board[nr][nc] == 'M') mines++;
            }
            if (mines > 0) {
                board[r][c] = (char) ('0' + mines);
                continue;
            }
            board[r][c] = 'B';
            for (int[] s : steps) {
                int nr = r + s[0], nc = c + s[1];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && board[nr][nc] == 'E') todo.add(new int[] {nr, nc});
            }
        }
        return board;
    }
}
