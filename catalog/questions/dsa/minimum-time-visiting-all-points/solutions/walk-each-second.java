class Solution {
    public int minTimeToVisitAllPoints(int[][] points) {
        int total = 0;
        int x = points[0][0], y = points[0][1];
        for (int i = 1; i < points.length; i++) {
            int goalX = points[i][0], goalY = points[i][1];
            int dx = Math.abs(goalX - x);
            int dy = Math.abs(goalY - y);
            while (dx > 0 || dy > 0) {
                if (dx > 0) {
                    x += goalX > x ? 1 : -1;
                    dx--;
                }
                if (dy > 0) {
                    y += goalY > y ? 1 : -1;
                    dy--;
                }
                total++;
            }
        }
        return total;
    }
}
