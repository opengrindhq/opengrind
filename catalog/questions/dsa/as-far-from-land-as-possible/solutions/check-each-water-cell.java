class Solution {
    public int maxDistance(int[][] grid) {
        int n = grid.length;
        List<int[]> land = new ArrayList<>();
        List<int[]> water = new ArrayList<>();
        int[][] dist = new int[n][n];
        for (int r = 0; r < n; r++) {
            for (int c = 0; c < n; c++) {
                if (grid[r][c] == 1) {
                    land.add(new int[]{r, c});
                } else {
                    water.add(new int[]{r, c});
                    dist[r][c] = -1;
                }
            }
        }
        if (land.isEmpty() || water.isEmpty()) return -1;
        int farthest = 0;
        for (int[] cell : water) {
            int r = cell[0], c = cell[1];
            int[] distances = new int[land.size()];
            for (int i = 0; i < distances.length; i++) {
                distances[i] = Math.abs(r - land.get(i)[0]) + Math.abs(c - land.get(i)[1]);
            }
            dist[r][c] = Arrays.stream(distances).min().getAsInt(); // only the nearest land counts
            farthest = Math.max(farthest, dist[r][c]);
        }
        return farthest;
    }
}
