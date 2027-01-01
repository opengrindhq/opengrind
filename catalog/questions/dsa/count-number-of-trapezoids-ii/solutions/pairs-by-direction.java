class Solution {
    public long countTrapezoids(int[][] points) {
        // Segments grouped by direction, then by the line they sit on.
        Map<List<Integer>, Map<Long, Long>> lines = new HashMap<>();
        // Segments grouped by middle (the ends added up), then by direction.
        Map<List<Integer>, Map<List<Integer>, Long>> mids = new HashMap<>();
        int n = points.length;
        for (int i = 0; i < n - 1; i++) {
            int x1 = points[i][0], y1 = points[i][1];
            for (int j = i + 1; j < n; j++) {
                int x2 = points[j][0], y2 = points[j][1];
                int across = x2 - x1, up = y2 - y1;
                // Point every segment to the right, or straight up.
                if (across < 0 || (across == 0 && up < 0)) {
                    across = -across;
                    up = -up;
                }
                int g = gcd(Math.abs(across), Math.abs(up));
                List<Integer> way = List.of(across / g, up / g);
                // Every point on the line through (x1, y1) with this direction gives the same value here.
                long line = (long) way.get(1) * x1 - (long) way.get(0) * y1;
                lines.computeIfAbsent(way, k -> new HashMap<>()).merge(line, 1L, Long::sum);
                List<Integer> mid = List.of(x1 + x2, y1 + y2);
                mids.computeIfAbsent(mid, k -> new HashMap<>()).merge(way, 1L, Long::sum);
            }
        }
        long counted = 0;
        // Two segments with one direction on different lines are the parallel sides of a shape.
        for (Map<Long, Long> lineCounts : lines.values()) {
            long segments = 0, sameLine = 0;
            for (long k : lineCounts.values()) {
                segments += k;
                sameLine += k * k;
            }
            long pairs = (segments * segments - sameLine) / 2;
            counted += pairs;
        }
        // Two segments that cross at one middle are a parallelogram's diagonals. It was counted twice.
        long total = counted;
        for (Map<List<Integer>, Long> wayCounts : mids.values()) {
            long crossing = 0, sameWay = 0;
            for (long k : wayCounts.values()) {
                crossing += k;
                sameWay += k * k;
            }
            long extra = (crossing * crossing - sameWay) / 2;
            total -= extra;
        }
        return total;
    }

    private static int gcd(int a, int b) {
        return b == 0 ? a : gcd(b, a % b);
    }
}
