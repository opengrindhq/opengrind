class Solution {
    private static final long MOD = 1_000_000_007L;
    private static final int[][] MOVES = {{-1, 0}, {0, -1}, {-1, -1}};
    private long best; // the best score so far, -1 if no route has reached E
    private long ways; // how many routes reach it

    public int[] pathsWithMaxScore(String[] board) {
        int n = board.length;
        best = -1;
        ways = 0;
        walk(board, n - 1, n - 1, 0);
        if (best < 0) return new int[]{0, 0};
        return new int[]{(int) best, (int) (ways % MOD)};
    }

    private void walk(String[] board, int r, int c, int score) {
        if (r == 0 && c == 0) {
            int total = score; // a finished route
            if (total > best) {
                best = total;
                ways = 1;
            } else if (total == best) {
                ways++;
            }
            return;
        }
        for (int[] move : MOVES) {
            int nr = r + move[0], nc = c + move[1];
            if (nr >= 0 && nc >= 0 && board[nr].charAt(nc) != 'X') {
                char cell = board[nr].charAt(nc);
                walk(board, nr, nc, score + (cell >= '1' && cell <= '9' ? cell - '0' : 0));
            }
        }
    }
}
