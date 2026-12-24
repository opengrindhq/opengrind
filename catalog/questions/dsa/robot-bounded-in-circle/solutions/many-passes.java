class Solution {
    public boolean isRobotBounded(String instructions) {
        int x = 0, y = 0;
        int dx = 0, dy = 1;  // facing north
        for (int i = 0; i < 1000; i++) {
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
            if (x == 0 && y == 0) {
                return true;
            }
        }
        return false;
    }
}
