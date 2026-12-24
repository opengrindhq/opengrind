class Solution {
    private static final int[][] OFFSETS = {{-1, -1}, {-1, 0}, {-1, 1}, {0, -1}, {0, 1}, {1, -1}, {1, 0}, {1, 1}};

    public char[][] updateBoard(char[][] board, int[] click) {
        int rows = board.length, cols = board[0].length;
        int r0 = click[0], c0 = click[1];
        if (board[r0][c0] == 'M') {
            board[r0][c0] = 'X';
            return board;
        }
        Deque<int[]> queue = new ArrayDeque<>();
        queue.add(new int[] {r0, c0});
        while (!queue.isEmpty()) {
            int[] taken = queue.poll();
            int r = taken[0], c = taken[1];
            char cell = board[r][c];
            if (cell != 'E') continue;  // already opened through another blank
            List<int[]> around = new ArrayList<>();
            for (int[] step : OFFSETS) {
                int nr = r + step[0], nc = c + step[1];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols) around.add(new int[] {nr, nc});
            }
            int mines = 0;
            for (int[] next : around) {
                if (board[next[0]][next[1]] == 'M') mines++;
            }
            if (mines > 0) {
                board[r][c] = (char) ('0' + mines);  // a digit stops here
                continue;
            }
            board[r][c] = 'B';
            List<int[]> joined = new ArrayList<>();
            for (int[] next : around) {
                if (board[next[0]][next[1]] == 'E') joined.add(next);
            }
            queue.addAll(joined);
        }
        return board;
    }
}
