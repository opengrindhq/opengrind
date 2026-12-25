class Solution {
    public int[][] highestPeak(int[][] isWater) {
        int m = isWater.length, n = isWater[0].length;
        int[][] height = new int[m][n];
        List<int[]> queue = new ArrayList<>();
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                height[r][c] = -1;
                if (isWater[r][c] == 1) {
                    height[r][c] = 0;
                    queue.add(new int[]{r, c});
                }
            }
        }
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        int head = 0; // the front of the queue
        while (head < queue.size()) {
            int r = queue.get(head)[0], c = queue.get(head)[1];
            head++;
            int limit = height[r][c] + 1; // the most a neighbour can be
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < m && nc >= 0 && nc < n && height[nr][nc] == -1) {
                    height[nr][nc] = limit;
                    queue.add(new int[]{nr, nc});
                }
            }
        }
        return height;
    }
}
