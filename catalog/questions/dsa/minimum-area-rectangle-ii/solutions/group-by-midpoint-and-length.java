class Solution {
    public double minAreaFreeRect(int[][] points) {
        // Each pair of points is a candidate diagonal, grouped by its midpoint sum and squared length.
        Map<String, List<long[]>> groups = new HashMap<>();
        double best = -1;
        for (int i = 0; i < points.length; i++) {
            for (int j = i + 1; j < points.length; j++) {
                long x1 = points[i][0], y1 = points[i][1];
                long x2 = points[j][0], y2 = points[j][1];
                String key = (x1 + x2) + "," + (y1 + y2) + "," + ((x1 - x2) * (x1 - x2) + (y1 - y2) * (y1 - y2));
                for (long[] d : groups.getOrDefault(key, List.of())) {
                    // Two diagonals in one group form a rectangle; its area is half their cross product.
                    double area = Math.abs((x2 - x1) * d[1] - (y2 - y1) * d[0]) / 2.0;
                    if (best < 0 || area < best) best = area;
                }
                groups.computeIfAbsent(key, k -> new ArrayList<>()).add(new long[]{x2 - x1, y2 - y1});
            }
        }
        return best < 0 ? 0.0 : best;
    }
}
