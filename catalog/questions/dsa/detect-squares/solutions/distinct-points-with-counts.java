class DetectSquares {
    // x * 1001 + y -> how many copies are stored; no coordinate passes 1000, so two points never share a key
    private final Map<Integer, Integer> counts = new HashMap<>();

    private static int key(int x, int y) {
        return x * 1001 + y;
    }

    public DetectSquares() {
    }

    public void add(int[] point) {
        counts.merge(key(point[0], point[1]), 1, Integer::sum);
    }

    public int count(int[] point) {
        int x = point[0], y = point[1];
        long ways = 0;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int px = entry.getKey() / 1001, py = entry.getKey() % 1001;
            int copies = entry.getValue();
            int width = Math.abs(px - x), height = Math.abs(py - y);
            long squares = 0;
            // Equal and above zero: this point can be the corner across from the query.
            if (width == height && width > 0) {
                // The other two corners have no choice left. A missing point has no copies.
                int onRow = counts.getOrDefault(key(px, y), 0);
                int onColumn = counts.getOrDefault(key(x, py), 0);
                squares = (long) copies * onRow * onColumn;
            }
            ways += squares;
        }
        return (int) ways;
    }
}
