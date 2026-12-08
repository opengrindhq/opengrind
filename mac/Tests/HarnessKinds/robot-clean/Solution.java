class Solution {
    private static final int[][] STEPS = {{-1, 0}, {0, 1}, {1, 0}, {0, -1}};

    public void cleanRoom(Robot robot) {
        visit(robot, new HashSet<>(), 0, 0, 0);
    }

    private void goBack(Robot robot) {
        robot.turnRight();
        robot.turnRight();
        robot.move();
        robot.turnRight();
        robot.turnRight();
    }

    private void visit(Robot robot, Set<String> seen, int row, int col, int facing) {
        seen.add(row + "," + col);
        robot.clean();
        for (int i = 0; i < 4; i++) {
            int d = (facing + i) % 4;
            int r = row + STEPS[d][0], c = col + STEPS[d][1];
            if (!seen.contains(r + "," + c) && robot.move()) {
                visit(robot, seen, r, c, d);
                goBack(robot);
            }
            robot.turnRight();
        }
    }
}
