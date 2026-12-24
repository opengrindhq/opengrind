class DetectSquares {
    private final List<int[]> points = new ArrayList<>();  // every point added, copies included

    public DetectSquares() {
    }

    public void add(int[] point) {
        points.add(new int[] {point[0], point[1]});
    }

    private int copiesAt(int x, int y) {
        int copies = 0;
        for (int[] stored : points) {
            if (stored[0] == x && stored[1] == y) copies++;
        }
        return copies;
    }

    public int count(int[] point) {
        int x = point[0], y = point[1];
        long ways = 0;
        for (int[] stored : points) {
            int px = stored[0], py = stored[1];
            int width = Math.abs(px - x), height = Math.abs(py - y);
            long squares = 0;
            if (width == height && width > 0) {
                // Count the copies of each of the two other corners by scanning the whole list.
                int onRow = copiesAt(px, y);
                int onColumn = copiesAt(x, py);
                squares = (long) onRow * onColumn;
            }
            ways += squares;
        }
        return (int) ways;
    }
}
