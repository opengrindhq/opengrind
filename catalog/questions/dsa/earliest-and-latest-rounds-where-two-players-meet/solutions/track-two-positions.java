class Solution {
    private int[][][] minRounds = new int[29][29][29];
    private int[][][] maxRounds = new int[29][29][29];
    private boolean[][][] known = new boolean[29][29][29];

    public int[] earliestAndLatest(int n, int firstPlayer, int secondPlayer) {
        return solve(n, firstPlayer, secondPlayer);
    }

    // A surviving player counts before the first chosen player (1, 0), between them (0, 1), or after both (0, 0).
    private static int[] place(int p, int l, int r) {
        if (p < l) return new int[]{1, 0};
        if (p > l && p < r) return new int[]{0, 1};
        return new int[]{0, 0};
    }

    // Rounds until the two chosen players meet, as {earliest, latest}, from a row of m players. Positions are 1-based.
    private int[] solve(int m, int l, int r) {
        if (l + r == m + 1) return new int[]{1, 1};
        if (known[m][l][r]) return new int[]{minRounds[m][l][r], maxRounds[m][l][r]};
        boolean[][] reach = new boolean[30][30];
        reach[0][0] = true;
        for (int i = 1; i <= m / 2; i++) {
            int j = m + 1 - i;
            // A pair holding a chosen player: that player always goes on.
            if (i == l || i == r || j == l || j == r) continue;
            boolean[][] next = new boolean[30][30];
            for (int a = 0; a < 30; a++) {
                for (int b = 0; b < 30; b++) {
                    if (!reach[a][b]) continue;
                    for (int p : new int[]{i, j}) {
                        int[] d = place(p, l, r);
                        next[a + d[0]][b + d[1]] = true;
                    }
                }
            }
            reach = next;
        }
        if (m % 2 == 1) {
            int mid = (m + 1) / 2;
            if (mid != l && mid != r) {
                boolean[][] next = new boolean[30][30];
                int[] d = place(mid, l, r);
                for (int a = 0; a < 30; a++) {
                    for (int b = 0; b < 30; b++) {
                        if (reach[a][b]) next[a + d[0]][b + d[1]] = true;
                    }
                }
                reach = next;
            }
        }
        int nextRows = (m + 1) / 2;
        int lo = Integer.MAX_VALUE, hi = 0;
        for (int a = 0; a < 30; a++) {
            for (int b = 0; b < 30; b++) {
                if (!reach[a][b]) continue;
                int[] sub = solve(nextRows, a + 1, a + b + 2);
                lo = Math.min(lo, sub[0]);
                hi = Math.max(hi, sub[1]);
            }
        }
        known[m][l][r] = true;
        minRounds[m][l][r] = lo + 1;
        maxRounds[m][l][r] = hi + 1;
        return new int[]{lo + 1, hi + 1};
    }
}
