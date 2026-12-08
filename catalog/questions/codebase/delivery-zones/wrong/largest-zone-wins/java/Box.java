/** The smallest upright rectangle around a shape. */
final class Box {
    final int minX;
    final int minY;
    final int maxX;
    final int maxY;

    Box(int minX, int minY, int maxX, int maxY) {
        this.minX = minX;
        this.minY = minY;
        this.maxX = maxX;
        this.maxY = maxY;
    }

    static Box around(int[][] points) {
        int minX = Integer.MAX_VALUE;
        int minY = Integer.MAX_VALUE;
        int maxX = Integer.MIN_VALUE;
        int maxY = Integer.MIN_VALUE;
        for (int[] p : points) {
            minX = Math.min(minX, p[0]);
            minY = Math.min(minY, p[1]);
            maxX = Math.max(maxX, p[0]);
            maxY = Math.max(maxY, p[1]);
        }
        return new Box(minX, minY, maxX, maxY);
    }

    int width() {
        return maxX - minX;
    }

    int height() {
        return maxY - minY;
    }

    boolean contains(int x, int y) {
        return minX <= x && x <= maxX && minY <= y && y <= maxY;
    }

    boolean overlaps(Box other) {
        return !(other.minX > maxX || other.maxX < minX || other.minY > maxY || other.maxY < minY);
    }
}
