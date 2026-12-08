class Solution {
    public boolean isRectangleCover(int[][] rectangles) {
        long area = 0;
        int left = Integer.MAX_VALUE, bottom = Integer.MAX_VALUE;
        int right = Integer.MIN_VALUE, top = Integer.MIN_VALUE;
        Set<Long> vertices = new HashSet<>();
        for (int[] r : rectangles) {
            int x1 = r[0], y1 = r[1], x2 = r[2], y2 = r[3];
            area += (long) (x2 - x1) * (y2 - y1);
            left = Math.min(left, x1);
            bottom = Math.min(bottom, y1);
            right = Math.max(right, x2);
            top = Math.max(top, y2);
            // A point shared by an even number of pieces drops out; only the outer vertices of an exact fill remain.
            for (long p : new long[] {key(x1, y1), key(x1, y2), key(x2, y1), key(x2, y2)}) {
                if (!vertices.remove(p)) vertices.add(p);
            }
        }
        Set<Long> outer = Set.of(key(left, bottom), key(left, top), key(right, bottom), key(right, top));
        return area == (long) (right - left) * (top - bottom) && vertices.equals(outer);
    }

    private long key(int x, int y) {
        return ((long) x << 32) | (y & 0xffffffffL);
    }
}
