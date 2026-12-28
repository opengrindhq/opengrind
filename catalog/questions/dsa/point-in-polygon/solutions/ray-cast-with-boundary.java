class Solution {
    public int pointInPolygon(int[] xs, int[] ys, int px, int py) {
        int n = xs.length;
        boolean inside = false;
        for (int i = 0; i < n; i++) {
            int j = (i + 1) % n;
            int x1 = xs[i], y1 = ys[i], x2 = xs[j], y2 = ys[j];
            int cross = (x2 - x1) * (py - y1) - (y2 - y1) * (px - x1);
            boolean touching = cross == 0 && Math.min(x1, x2) <= px && px <= Math.max(x1, x2) && Math.min(y1, y2) <= py && py <= Math.max(y1, y2);
            if (touching) {
                return 1;
            }
            boolean spans = (y1 > py) != (y2 > py);
            if (spans) {
                long lhs = (long) (px - x1) * (y2 - y1);
                long rhs = (long) (py - y1) * (x2 - x1);
                boolean hit = (y2 > y1) ? lhs < rhs : lhs > rhs;
                if (hit) inside = !inside;
            }
        }
        return inside ? 1 : 0;
    }
}
