class Robot {
    // East, North, West, South: counterclockwise order.
    private static final int[][] DIRS = {{1, 0}, {0, 1}, {-1, 0}, {0, -1}};
    private static final String[] NAMES = {"East", "North", "West", "South"};
    private final int w, h;
    private int x = 0, y = 0, d = 0;

    public Robot(int width, int height) {
        this.w = width;
        this.h = height;
    }

    public void step(int num) {
        for (int i = 0; i < num; i++) {
            int dx = DIRS[d][0], dy = DIRS[d][1];
            int aheadX = x + dx;
            int aheadY = y + dy;
            if (aheadX < 0 || aheadX >= w || aheadY < 0 || aheadY >= h) {
                d = (d + 1) % 4;  // blocked: turn, then take the step the new way
                dx = DIRS[d][0];
                dy = DIRS[d][1];
            }
            x += dx;
            y += dy;
        }
    }

    public int[] getPos() {
        return new int[]{x, y};
    }

    public String getDir() {
        return NAMES[d];
    }
}
