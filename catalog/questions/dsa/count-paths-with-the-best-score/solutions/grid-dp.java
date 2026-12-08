import java.util.Arrays;

class Solution {
    public int[] pathsWithMaxScore(String[] board) {
        final long MOD = 1_000_000_007L;
        int n = board.length;
        // best: best score of a route from S to each cell (-1 if none); ways: routes reaching that best score
        long[][] best = new long[n][n];
        long[][] ways = new long[n][n];
        for (long[] row : best) Arrays.fill(row, -1);
        best[n - 1][n - 1] = 0;
        ways[n - 1][n - 1] = 1;
        int[] dr = {1, 0, 1}, dc = {0, 1, 1};
        for (int r = n - 1; r >= 0; r--)
            for (int c = n - 1; c >= 0; c--) {
                if ((r == n - 1 && c == n - 1) || board[r].charAt(c) == 'X') continue;
                long top = -1, count = 0;
                for (int k = 0; k < 3; k++) {
                    int pr = r + dr[k], pc = c + dc[k];
                    if (pr < n && pc < n && best[pr][pc] >= 0) {
                        if (best[pr][pc] > top) {
                            top = best[pr][pc];
                            count = ways[pr][pc];
                        } else if (best[pr][pc] == top) {
                            count = (count + ways[pr][pc]) % MOD;
                        }
                    }
                }
                if (top >= 0) {
                    char cell = board[r].charAt(c);
                    best[r][c] = top + (cell >= '1' && cell <= '9' ? cell - '0' : 0);
                    ways[r][c] = count;
                }
            }
        if (best[0][0] < 0) return new int[]{0, 0};
        return new int[]{(int) best[0][0], (int) ways[0][0]};
    }
}
