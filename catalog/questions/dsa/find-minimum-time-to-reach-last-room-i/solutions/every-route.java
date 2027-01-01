class Solution {
    private int rows, cols;
    private boolean[][] onRoute;

    public int minTimeToReach(int[][] moveTime) {
        rows = moveTime.length;
        cols = moveTime[0].length;
        onRoute = new boolean[rows][cols];
        return (int) walk(moveTime, 0, 0, 0);
    }

    // The earliest second in the last room, from room (i, j) at second now.
    private long walk(int[][] moveTime, int i, int j, long now) {
        boolean atEnd = i == rows - 1 && j == cols - 1;
        if (atEnd) return now;
        onRoute[i][j] = true;
        long earliest = Long.MAX_VALUE;
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        for (int d = 0; d < 4; d++) {
            int x = i + dr[d], y = j + dc[d];
            if (x < 0 || x >= rows || y < 0 || y >= cols || onRoute[x][y]) continue;
            long start = Math.max(now, moveTime[x][y]); // wait for the room to open
            earliest = Math.min(earliest, walk(moveTime, x, y, start + 1));
        }
        onRoute[i][j] = false;
        return earliest;
    }
}
