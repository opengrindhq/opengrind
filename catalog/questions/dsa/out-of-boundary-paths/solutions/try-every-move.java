class Solution {
    private static final long MOD = 1_000_000_007L;
    // down, up, right, left
    private static final int[] DR = {1, -1, 0, 0};
    private static final int[] DC = {0, 0, 1, -1};

    public int findPaths(int m, int n, int maxMove, int startRow, int startColumn) {
        if (maxMove == 0) return 0;
        long answer = walk(m, n, startRow, startColumn, maxMove);
        return (int) answer;
    }

    private long walk(int m, int n, int r, int c, int movesLeft) {
        long exits = 0;   // moves from this cell that leave the grid: each ends one path
        long onward = 0;  // paths that stay on now and leave on a later move
        for (int way = 0; way < 4; way++) {
            int nr = r + DR[way], nc = c + DC[way];
            if (nr < 0 || nr >= m || nc < 0 || nc >= n)
                exits++;
            else if (movesLeft > 1)
                onward += walk(m, n, nr, nc, movesLeft - 1);
        }
        long total = (exits + onward) % MOD;
        return total;
    }
}
