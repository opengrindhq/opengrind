class Solution {
    public boolean isRobotBounded(String instructions) {
        int x = 0, y = 0;
        int dx = 0, dy = 1;  // facing north
        for (char c : instructions.toCharArray()) {
            if (c == 'G') {
                x += dx;
                y += dy;
            } else if (c == 'L') {
                int t = dx;
                dx = -dy;
                dy = t;
            } else {
                int t = dx;
                dx = dy;
                dy = -t;
            }
        }
        boolean home = x == 0 && y == 0;
        boolean turned = dx != 0 || dy != 1;
        // Either one is enough: the passes that follow bring the robot back to the start.
        return home || turned;
    }
}
