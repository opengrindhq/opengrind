class Solution {
    private int rows, cols;
    private boolean[][] onRoute;

    public int minTimeToReach(int[][] moveTime) {
        rows = moveTime.length;
        cols = moveTime[0].length;
        onRoute = new boolean[rows][cols];
        return (int) walk(moveTime, 0, 0, 0, 1);
    }

    // The earliest second in the last room, from room (r, c) at second time, when the next step costs step.
    private long walk(int[][] moveTime, int r, int c, long time, int step) {
        boolean atEnd = r == rows - 1 && c == cols - 1;
        if (atEnd) return time;
        onRoute[r][c] = true;
        long earliest = Long.MAX_VALUE;
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        for (int d = 0; d < 4; d++) {
            int nr = r + dr[d], nc = c + dc[d];
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || onRoute[nr][nc]) continue;
            long start = Math.max(time, moveTime[nr][nc]); // wait for the room to open
            earliest = Math.min(earliest, walk(moveTime, nr, nc, start + step, 3 - step));
        }
        onRoute[r][c] = false;
        return earliest;
    }
}
