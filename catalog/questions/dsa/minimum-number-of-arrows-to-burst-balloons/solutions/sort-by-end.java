class Solution {
    public int findMinArrowShots(int[][] points) {
        Arrays.sort(points, (p, q) -> Integer.compare(p[1], q[1]));
        int arrows = 0;
        long lastShot = Long.MIN_VALUE;
        for (int[] balloon : points) {
            if (balloon[0] > lastShot) {
                arrows++;
                lastShot = balloon[1];
            }
        }
        return arrows;
    }
}
