/**
 * Plane geometry on the city's map.
 *
 * <p>A position is a point (x, y): whole metres east and north of the city centre, so west and
 * south of it are negative. Keeping every coordinate an integer makes every test here exact:
 * cross products and areas are integers too, and nothing is rounded. They are worked out in
 * longs, since a product of two coordinates doesn't fit in an int.
 */
final class Geometry {
    private Geometry() {}

    /**
     * The turn from o to a to b: above zero for a left turn, below zero for a right turn, and zero
     * when the three points are on one line.
     */
    static long cross(long ox, long oy, long ax, long ay, long bx, long by) {
        return (ax - ox) * (by - oy) - (ay - oy) * (bx - ox);
    }

    /** Whether (px, py) lies on the segment from a to b, both ends included. */
    static boolean onSegment(long px, long py, long ax, long ay, long bx, long by) {
        if (cross(ax, ay, bx, by, px, py) != 0) {
            return false;
        }
        return Math.min(ax, bx) <= px && px <= Math.max(ax, bx)
                && Math.min(ay, by) <= py && py <= Math.max(ay, by);
    }

    /**
     * Twice the area the corners enclose, by the shoelace formula. It is kept doubled so that it
     * stays a whole number of square metres.
     */
    static long twiceArea(int[][] corners) {
        long total = 0;
        int n = corners.length;
        for (int i = 0; i < n; i++) {
            int[] previous = corners[(i + n - 1) % n];
            int[] current = corners[i];
            total += (long) previous[0] * current[1] - (long) current[0] * previous[1];
        }
        return total;
    }
}
