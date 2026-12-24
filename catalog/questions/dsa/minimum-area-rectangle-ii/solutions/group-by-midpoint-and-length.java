class Solution {
    public double minAreaFreeRect(int[][] points) {
        // Each pair of points is a possible diagonal, stored under its coordinate sums and squared length.
        Map<String, List<long[]>> groups = new HashMap<>();
        double best = -1;
        for (int i = 0; i < points.length; i++) {
            for (int j = i + 1; j < points.length; j++) {
                int[] p = points[i], q = points[j];
                long dx = q[0] - p[0], dy = q[1] - p[1];
                long sumX = p[0] + q[0], sumY = p[1] + q[1];
                long length2 = dx * dx + dy * dy;
                String key = sumX + "," + sumY + "," + length2;
                for (long[] e : groups.getOrDefault(key, List.of())) {
                    // Two diagonals in one group form a rectangle; its area is half their cross product.
                    long ex = e[0], ey = e[1];
                    double area = Math.abs(dx * ey - dy * ex) / 2.0;
                    if (best < 0 || area < best) best = area;
                }
                groups.computeIfAbsent(key, k -> new ArrayList<>()).add(new long[]{dx, dy});
            }
        }
        return best < 0 ? 0.0 : best;
    }
}
