class Solution {
    public long countTrapezoids(int[][] points) {
        // Segments grouped by direction, then by the line they sit on.
        Map<List<Integer>, Map<Long, Long>> lines = new HashMap<>();
        // Segments grouped by midpoint (sum of endpoints), then by direction.
        Map<List<Integer>, Map<List<Integer>, Long>> mids = new HashMap<>();
        int n = points.length;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int dx = points[j][0] - points[i][0];
                int dy = points[j][1] - points[i][1];
                if (dx < 0 || (dx == 0 && dy < 0)) {
                    dx = -dx;
                    dy = -dy;
                }
                int g = gcd(Math.abs(dx), Math.abs(dy));
                dx /= g;
                dy /= g;
                long c = (long) dy * points[i][0] - (long) dx * points[i][1];
                List<Integer> dir = List.of(dx, dy);
                lines.computeIfAbsent(dir, k -> new HashMap<>()).merge(c, 1L, Long::sum);
                List<Integer> mid = List.of(points[i][0] + points[j][0], points[i][1] + points[j][1]);
                mids.computeIfAbsent(mid, k -> new HashMap<>()).merge(dir, 1L, Long::sum);
            }
        }
        long total = 0;
        for (Map<Long, Long> byLine : lines.values()) {
            long t = 0, same = 0;
            for (long k : byLine.values()) {
                t += k;
                same += k * k;
            }
            total += (t * t - same) / 2;
        }
        for (Map<List<Integer>, Long> byDir : mids.values()) {
            long t = 0, same = 0;
            for (long k : byDir.values()) {
                t += k;
                same += k * k;
            }
            total -= (t * t - same) / 2;
        }
        return total;
    }

    private static int gcd(int a, int b) {
        return b == 0 ? a : gcd(b, a % b);
    }
}
