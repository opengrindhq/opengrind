import java.util.ArrayList;
import java.util.List;

/**
 * One delivery zone: a part of the city drawn as a polygon, with an id.
 *
 * <p>The corners go around the zone in order, and each corner is joined to the next by a straight
 * side. The sides never cross each other. A point on a side, or on a corner, is in the zone: a
 * kitchen delivers to both sides of the street that bounds it.
 */
final class Zone {
    /** One side of the zone, from corner a to corner b. */
    static final class Side {
        final int ax;
        final int ay;
        final int bx;
        final int by;

        Side(int[] a, int[] b) {
            this.ax = a[0];
            this.ay = a[1];
            this.bx = b[0];
            this.by = b[1];
        }
    }

    final String id;
    final int[][] corners;
    final List<Side> sides = new ArrayList<>();
    final Box box;
    final long size; // twice the area, in square metres

    Zone(String id, int[][] corners) {
        this.id = id;
        this.corners = corners;
        for (int i = 0; i < corners.length; i++) {
            sides.add(new Side(corners[i], corners[(i + 1) % corners.length]));
        }
        this.box = Box.around(corners);
        this.size = Math.abs(Geometry.twiceArea(corners));
    }

    double areaKm2() {
        return size / 2.0 / 1_000_000;
    }

    /** Whether the point (x, y) is in the zone, its border included. */
    boolean contains(int x, int y) {
        if (!box.contains(x, y)) {
            return false;
        }
        if (onBorder(x, y)) {
            return true;
        }
        return crossings(x, y) % 2 == 1;
    }

    boolean onBorder(int x, int y) {
        for (Side s : sides) {
            if (Geometry.onSegment(x, y, s.ax, s.ay, s.bx, s.by)) {
                return true;
            }
        }
        return false;
    }

    /**
     * How many sides a ray from (x, y) toward larger x passes through. A point that is not on the
     * border is inside when that number is odd.
     */
    int crossings(int x, int y) {
        int count = 0;
        for (Side s : sides) {
            if (s.ay == s.by) {
                continue;
            }
            if (Math.min(s.ay, s.by) <= y && y <= Math.max(s.ay, s.by) && y != s.by) {
                double at = s.ax + (double) ((long) (y - s.ay) * (s.bx - s.ax)) / (s.by - s.ay);
                if (at > x) {
                    count++;
                }
            }
        }
        return count;
    }

    @Override
    public String toString() {
        return String.format("Zone(%s, %d corners)", id, corners.length);
    }
}
