class Solution {
    public void fillDistances(int[][] rooms) {
        final int INF = 2147483647; // an open room with no distance yet
        int m = rooms.length, n = rooms[0].length;
        List<int[]> queue = new ArrayList<>();
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (rooms[r][c] == 0) queue.add(new int[]{r, c});
            }
        }
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        int head = 0;
        while (head < queue.size()) {
            int r = queue.get(head)[0], c = queue.get(head)[1];
            head++;
            int distance = rooms[r][c] + 1;
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && rooms[nr][nc] == INF) {
                    rooms[nr][nc] = distance;
                    queue.add(new int[]{nr, nc});
                }
            }
        }
    }
}
