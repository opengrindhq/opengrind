class Solution {
    public int minAreaRect(int[][] points) {
        Set<Long> present = new HashSet<>();
        for (int[] p : points) {
            present.add(key(p[0], p[1]));
        }
        long best = -1;
        for (int i = 0; i < points.length - 1; i++) {
            int x1 = points[i][0], y1 = points[i][1];
            for (int j = i + 1; j < points.length; j++) {
                int x2 = points[j][0], y2 = points[j][1];
                int width = Math.abs(x1 - x2), height = Math.abs(y1 - y2);
                long area = (long) width * height;
                // Points that share an x or a y span no area, so they can't be opposite corners.
                boolean rectangle = area > 0 && present.contains(key(x1, y2)) && present.contains(key(x2, y1));
                if (rectangle && (best < 0 || area < best)) best = area;
            }
        }
        return best < 0 ? 0 : (int) best;
    }

    // Each point becomes one number, so the set can look it up.
    private long key(int x, int y) {
        return x * 100001L + y;
    }
}
