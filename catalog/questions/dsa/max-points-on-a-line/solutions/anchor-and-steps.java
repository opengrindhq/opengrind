class Solution {
    public int maxPoints(int[][] points) {
        int n = points.length;
        int best = Math.min(n, 2);
        for (int i = 0; i < n; i++) {
            int x1 = points[i][0], y1 = points[i][1];
            Map<Long, Integer> steps = new HashMap<>();
            for (int j = 0; j < n; j++) {
                if (j == i) continue;
                int x2 = points[j][0], y2 = points[j][1];
                int dx = x2 - x1;
                int dy = y2 - y1;
                // A line runs both ways: turn the step to point right, or straight up.
                if (dx < 0 || (dx == 0 && dy < 0)) {
                    dx = -dx;
                    dy = -dy;
                }
                int g = gcd(Math.abs(dx), Math.abs(dy));
                // Dividing by the common factor gives every point on one line the same key.
                long key = (long) (dx / g) * 100000L + (dy / g);
                steps.merge(key, 1, Integer::sum);
            }
            int most = 0;
            for (int others : steps.values()) most = Math.max(most, others);
            int through = most + 1;  // the anchor is on the line too
            best = Math.max(best, through);
        }
        return best;
    }

    private static int gcd(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
