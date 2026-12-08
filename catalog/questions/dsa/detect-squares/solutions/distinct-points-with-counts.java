class DetectSquares {
    // Copies of each distinct point, keyed by x * 1001 + y.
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
            if (px == x || Math.abs(px - x) != Math.abs(py - y)) continue;
            int a = counts.getOrDefault(key(px, y), 0);
            int b = counts.getOrDefault(key(x, py), 0);
            ways += (long) entry.getValue() * a * b;
        }
        return (int) ways;
    }
}
