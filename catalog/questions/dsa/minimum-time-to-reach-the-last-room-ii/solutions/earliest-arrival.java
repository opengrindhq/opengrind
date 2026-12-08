class Solution {
    public int minTimeToReach(int[][] moveTime) {
        int rows = moveTime.length, cols = moveTime[0].length;
        long[][][] best = new long[rows][cols][2];
        for (long[][] row : best) {
            for (long[] cell : row) Arrays.fill(cell, Long.MAX_VALUE);
        }
        // Each heap entry is {time, row, column, parity}.
        PriorityQueue<long[]> heap = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        best[0][0][0] = 0;
        heap.add(new long[]{0, 0, 0, 0});
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        while (!heap.isEmpty()) {
            long[] state = heap.poll();
            long time = state[0];
            int r = (int) state[1], c = (int) state[2], parity = (int) state[3];
            if (time > best[r][c][parity]) continue;
            if (r == rows - 1 && c == cols - 1) return (int) time;
            long step = parity == 0 ? 1 : 2;
            for (int d = 0; d < 4; d++) {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                long arrive = Math.max(time, moveTime[nr][nc]) + step;
                int np = 1 - parity;
                if (arrive < best[nr][nc][np]) {
                    best[nr][nc][np] = arrive;
                    heap.add(new long[]{arrive, nr, nc, np});
                }
            }
        }
        return -1;
    }
}
