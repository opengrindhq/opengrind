class Solution {
    public int minTimeToReach(int[][] moveTime) {
        int rows = moveTime.length, cols = moveTime[0].length;
        long[][] earliest = new long[rows][cols];
        for (long[] row : earliest) {
            Arrays.fill(row, Long.MAX_VALUE);
        }
        earliest[0][0] = 0;
        PriorityQueue<long[]> queue = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        queue.add(new long[] {0, 0, 0});
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        while (!queue.isEmpty()) {
            long[] top = queue.poll();
            long now = top[0];
            int i = (int) top[1], j = (int) top[2];
            if (i == rows - 1 && j == cols - 1) return (int) now;
            if (now > earliest[i][j]) continue;
            for (int d = 0; d < 4; d++) {
                int x = i + dr[d], y = j + dc[d];
                if (x < 0 || x >= rows || y < 0 || y >= cols) continue;
                long opens = moveTime[x][y];
                long start = Math.max(now, opens); // wait until the room opens
                long arrive = start + 1;           // then spend one second stepping in
                if (arrive < earliest[x][y]) {
                    earliest[x][y] = arrive;
                    queue.add(new long[] {arrive, x, y});
                }
            }
        }
        return -1;
    }
}
