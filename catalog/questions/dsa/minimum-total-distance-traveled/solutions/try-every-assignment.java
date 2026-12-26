class Solution {
    private int[] robot;
    private int[][] factory;
    private int[] room;

    public long minimumTotalDistance(int[] robot, int[][] factory) {
        this.robot = robot;
        this.factory = factory;
        room = new int[factory.length];
        for (int j = 0; j < factory.length; j++) room[j] = factory[j][1];
        return assign(0);
    }

    // The least total distance for robot k and every robot after it, with the room left now.
    private long assign(int k) {
        if (k == robot.length) return 0;
        long x = robot[k];
        long best = Long.MAX_VALUE;
        for (int j = 0; j < factory.length; j++) {
            if (room[j] > 0) {
                long pos = factory[j][0];
                room[j]--;
                long walk = Math.abs(x - pos);
                long rest = assign(k + 1);
                long cost = walk + rest;
                room[j]++;
                best = Math.min(best, cost);
            }
        }
        return best;
    }
}
