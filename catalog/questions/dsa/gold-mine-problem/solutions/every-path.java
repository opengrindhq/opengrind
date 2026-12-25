class Solution {
    // The most gold on a path from this cell to the last column.
    private int go(int[][] mine, int r, int c) {
        int n = mine.length, m = mine[0].length;
        int here = mine[r][c];
        if (c == m - 1) return here;
        int ahead = 0;
        for (int nr = r - 1; nr <= r + 1; nr++) {
            if (nr >= 0 && nr < n) ahead = Math.max(ahead, go(mine, nr, c + 1));
        }
        return here + ahead;
    }

    public int maxGold(int[][] mine) {
        int answer = 0;
        for (int r = 0; r < mine.length; r++) answer = Math.max(answer, go(mine, r, 0));
        return answer;
    }
}
