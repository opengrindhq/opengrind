class Solution {
    public int minRectanglesToCoverPoints(int[][] points, int w) {
        int[] xs = new int[points.length];
        for (int i = 0; i < points.length; i++) {
            xs[i] = points[i][0];
        }
        Arrays.sort(xs);
        int count = 0;
        long reach = -1;
        for (int x : xs) {
            if (x > reach) {
                count++;
                reach = (long) x + w;
            }
        }
        return count;
    }
}
