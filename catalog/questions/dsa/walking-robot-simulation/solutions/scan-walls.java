class Solution {
    public int robotSim(int[] commands, int[][] obstacles) {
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
                    if (isWall(obstacles, nx, ny)) break;
                    x = nx;
                    y = ny;
                    long dist = x * x + y * y;
                    best = Math.max(best, dist);
                }
            }
        }
        return (int) best;
    }

    // Looks at the walls one by one until one matches.
    private static boolean isWall(int[][] obstacles, long nx, long ny) {
        for (int[] w : obstacles) {
            if (w[0] == nx && w[1] == ny) return true;
        }
        return false;
    }
}
