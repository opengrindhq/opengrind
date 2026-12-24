class Solution {
    public int trapRainWater(int[][] heightMap) {
        int rows = heightMap.length, cols = heightMap[0].length;
        boolean[][] seen = new boolean[rows][cols];
        PriorityQueue<int[]> heap = new PriorityQueue<>((x, y) -> x[0] - y[0]);
        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                if (r == 0 || r == rows - 1 || c == 0 || c == cols - 1) {
                    heap.add(new int[] {heightMap[r][c], r, c});
                    seen[r][c] = true;
                }
            }
        }

        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        long total = 0;
        while (!heap.isEmpty()) {
            int[] top = heap.poll();
            int level = top[0], r = top[1], c = top[2];
            for (int k = 0; k < 4; k++) {
                int nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || seen[nr][nc]) continue;
                seen[nr][nc] = true;
                int h = heightMap[nr][nc];
                int surface = Math.max(level, h);  // the water level here, or the bare cell's own height
                int water = surface - h;
                total += water;
                int[] reached = {surface, nr, nc};
                heap.add(reached);
            }
        }
        return (int) total;
    }
}
