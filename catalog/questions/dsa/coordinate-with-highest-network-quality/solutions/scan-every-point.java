class Solution {
    public int[] bestCoordinate(int[][] towers, int radius) {
        // A point outside the 0 to 50 box can be moved toward it and never lose a tower or any signal.
        int bestQuality = -1;
        int[] best = {0, 0};
        for (int x = 0; x <= 50; x++) {
            for (int y = 0; y <= 50; y++) {
                int quality = 0;
                for (int[] t : towers) {
                    long dx = x - t[0], dy = y - t[1];
                    long d2 = dx * dx + dy * dy;
                    if (d2 <= (long) radius * radius) {
                        quality += (int) Math.floor(t[2] / (1 + Math.sqrt((double) d2)));
                    }
                }
                if (quality > bestQuality) {
                    bestQuality = quality;
                    best = new int[] {x, y};
                }
            }
        }
        return best;
    }
}
