class Solution {
    public int largestFreeRectangle(int[][] points) {
        boolean[][] occupied = new boolean[101][101];
        for (int[] p : points) occupied[p[0]][p[1]] = true;
        int best = -1;
        for (int[] a : points) {
            for (int[] b : points) {
                int x1 = a[0], y1 = a[1], x2 = b[0], y2 = b[1];
                if (x1 >= x2 || y1 >= y2) continue;
                if (!occupied[x1][y2] || !occupied[x2][y1]) continue;
                boolean blocked = false;
                for (int[] p : points) {
                    int x = p[0], y = p[1];
                    if (x1 <= x && x <= x2 && y1 <= y && y <= y2 && !((x == x1 || x == x2) && (y == y1 || y == y2))) {
                        blocked = true;
                        break;
                    }
                }
                int area = (x2 - x1) * (y2 - y1);
                if (!blocked) best = Math.max(best, area);
            }
        }
        return best;
    }
}
