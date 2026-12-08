class Solution {
    public int minAreaRect(int[][] points) {
        Set<Long> present = new HashSet<>();
        for (int[] p : points) {
            present.add((long) p[0] * 100001L + p[1]);
        }
        long best = -1;
        for (int i = 0; i < points.length; i++) {
            int x1 = points[i][0], y1 = points[i][1];
            for (int j = i + 1; j < points.length; j++) {
                int x2 = points[j][0], y2 = points[j][1];
                // Opposite corners must differ in both x and y.
                if (x1 == x2 || y1 == y2) continue;
                if (present.contains((long) x1 * 100001L + y2) && present.contains((long) x2 * 100001L + y1)) {
                    long area = (long) Math.abs(x1 - x2) * Math.abs(y1 - y2);
                    if (best < 0 || area < best) best = area;
                }
            }
        }
        return best < 0 ? 0 : (int) best;
    }
}
