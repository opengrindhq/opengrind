class Solution {
    public int[] bestCoordinate(int[][] towers, int radius) {
        // No tower reaches past its own spot plus the radius, so every point beyond that has quality 0.
        int lastX = 0, lastY = 0;
        for (int[] t : towers) {
            lastX = Math.max(lastX, t[0] + radius);
            lastY = Math.max(lastY, t[1] + radius);
        }
        int[][] totals = new int[lastX + 1][lastY + 1];
        for (int x = 0; x <= lastX; x++) {
            for (int y = 0; y <= lastY; y++) {
                int[] signals = new int[towers.length];
                for (int i = 0; i < towers.length; i++) {
                    long dx = x - towers[i][0], dy = y - towers[i][1];
                    long d2 = dx * dx + dy * dy;
                    if (d2 <= (long) radius * radius) {
                        signals[i] = (int) Math.floor(towers[i][2] / (1 + Math.sqrt((double) d2)));
                    }
                }
                for (int signal : signals) {
                    totals[x][y] += signal;
                }
            }
        }

        // Read the grid by x, then y, so the first of several equal totals is the one kept.
        int bestQuality = -1;
        int[] best = {0, 0};
        for (int x = 0; x <= lastX; x++) {
            for (int y = 0; y <= lastY; y++) {
                if (totals[x][y] > bestQuality) {
                    bestQuality = totals[x][y];
                    best = new int[] {x, y};
                }
            }
        }
        return best;
    }
}
