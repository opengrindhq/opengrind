class Solution {
    public int robotSim(int[] commands, int[][] obstacles) {
        Set<Long> walls = new HashSet<>();
        for (int[] w : obstacles) walls.add(key(w[0], w[1]));
        long dx = 0, dy = 1;  // facing north
        long x = 0, y = 0, best = 0;
        for (int cmd : commands) {
            if (cmd == -2) {  // turn left
                long t = dx;
                dx = -dy;
                dy = t;
            } else if (cmd == -1) {  // turn right
                long t = dx;
                dx = dy;
                dy = -t;
            } else {
                for (int step = 0; step < cmd; step++) {
                    long nx = x + dx, ny = y + dy;
                    if (walls.contains(key(nx, ny))) break;
                    x = nx;
                    y = ny;
                    long dist = x * x + y * y;
                    best = Math.max(best, dist);
                }
            }
        }
        return (int) best;
    }

    // Coordinates stay within about 10^5 of the origin, so this packs each pair into one number without clashes.
    private static long key(long x, long y) {
        return x * 1000003L + y;
    }
}
