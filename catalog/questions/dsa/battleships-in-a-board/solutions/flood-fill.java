class Solution {
    public int countBattleships(char[][] board) {
        int rows = board.length, cols = board[0].length, count = 0;
        boolean[][] seen = new boolean[rows][cols];
        int[] dy = {1, -1, 0, 0};
        int[] dx = {0, 0, 1, -1};
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (board[r][c] != 'X' || seen[r][c]) continue;
                count++;
                seen[r][c] = true;
                Deque<int[]> stack = new ArrayDeque<>();
                stack.push(new int[]{r, c});
                while (!stack.isEmpty()) {
                    int[] taken = stack.pop();
                    int y = taken[0], x = taken[1];
                    for (int k = 0; k < 4; k++) {
                        int ny = y + dy[k], nx = x + dx[k];
                        if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && board[ny][nx] == 'X' && !seen[ny][nx]) {
                            seen[ny][nx] = true;
                            stack.push(new int[]{ny, nx});
                        }
                    }
                }
            }
        }
        return count;
    }
}
