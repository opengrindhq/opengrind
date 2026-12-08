class Solution {
    public int maxPoints(int[][] points) {
        int n = points.length;
        int best = Math.min(n, 2);
        for (int i = 0; i < n; i++) {
            Map<Long, Integer> steps = new HashMap<>();
            for (int j = 0; j < n; j++) {
                if (j == i) continue;
                int dx = points[j][0] - points[i][0];
                int dy = points[j][1] - points[i][1];
                if (dx < 0 || (dx == 0 && dy < 0)) {
                    dx = -dx;
                    dy = -dy;
                }
                int g = gcd(Math.abs(dx), Math.abs(dy));
                long key = (long) (dx / g) * 100000L + (dy / g);
                steps.merge(key, 1, Integer::sum);
            }
            for (int count : steps.values()) {
                best = Math.max(best, count + 1);
            }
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
