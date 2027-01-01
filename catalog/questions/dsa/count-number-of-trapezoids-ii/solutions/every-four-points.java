class Solution {
    public long countTrapezoids(int[][] points) {
        int n = points.length;
        long total = 0;
        for (int i = 0; i < n - 3; i++) {
            for (int j = i + 1; j < n - 2; j++) {
                for (int k = j + 1; k < n - 1; k++) {
                    for (int m = k + 1; m < n; m++) {
                        // Four points split into two pairs in three ways.
                        int[][] splits = {{i, j, k, m}, {i, k, j, m}, {i, m, j, k}};
                        int parallel = 0;
                        for (int[] split : splits) {
                            if (sidesMatch(points, split[0], split[1], split[2], split[3])) parallel++;
                        }
                        // One parallel split or two, it is still one shape.
                        if (parallel > 0) total++;
                    }
                }
            }
        }
        return total;
    }

    // True when segment p-q is parallel to segment r-s and on a different line.
    private static boolean sidesMatch(int[][] points, int p, int q, int r, int s) {
        long px = points[p][0], py = points[p][1];
        long qx = points[q][0], qy = points[q][1];
        long rx = points[r][0], ry = points[r][1];
        long sx = points[s][0], sy = points[s][1];
        boolean sameWay = (qx - px) * (sy - ry) == (qy - py) * (sx - rx);
        return sameWay && (qx - px) * (ry - py) != (qy - py) * (rx - px);
    }
}
