class Solution {
    public void cleanRoom(Robot robot) {
        int[][] steps = {{-1, 0}, {0, 1}, {1, 0}, {0, -1}};
        int[] facing = {0};
        Set<String> seen = new HashSet<>();
        seen.add("0,0");
        robot.clean();
        List<int[]> stack = new ArrayList<>();  // row, col, next direction to try
        stack.add(new int[] {0, 0, 0});
        Deque<Integer> entered = new ArrayDeque<>();  // the direction taken into each cell on the stack, except the first
        while (!stack.isEmpty()) {
            int[] frame = stack.get(stack.size() - 1);
            if (frame[2] == 4) {
                stack.remove(stack.size() - 1);
                if (!entered.isEmpty()) {
                    turnTo(robot, facing, (entered.pop() + 2) % 4);
                    robot.move();
                }
                continue;
            }
            int d = frame[2]++;
            int r = frame[0] + steps[d][0], c = frame[1] + steps[d][1];
            if (seen.contains(r + "," + c)) continue;
            turnTo(robot, facing, d);
            if (robot.move()) {
                seen.add(r + "," + c);
                robot.clean();
                stack.add(new int[] {r, c, 0});
                entered.push(d);
            }
        }
    }

    private void turnTo(Robot robot, int[] facing, int d) {
        while (facing[0] != d) {
            robot.turnRight();
            facing[0] = (facing[0] + 1) % 4;
        }
    }
}
