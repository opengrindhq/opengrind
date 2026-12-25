class Solution {
    public int[][] highestPeak(int[][] isWater) {
        int m = isWater.length, n = isWater[0].length;
        List<int[]> water = new ArrayList<>();
        List<int[]> land = new ArrayList<>();
        int[][] height = new int[m][n];
        for (int r = 0; r < m; r++) {
            for (int c = 0; c < n; c++) {
                if (isWater[r][c] == 1) {
                    water.add(new int[]{r, c});
                } else {
                    land.add(new int[]{r, c});
                    height[r][c] = -1;
                }
            }
        }
        for (int[] cell : land) {
            int r = cell[0], c = cell[1];
            int[] limits = new int[water.size()];
            for (int i = 0; i < limits.length; i++) {
                limits[i] = Math.abs(r - water.get(i)[0]) + Math.abs(c - water.get(i)[1]);
            }
            height[r][c] = Arrays.stream(limits).min().getAsInt(); // every limit must hold, so the lowest decides
        }
        return height;
    }
}
