class Router {
    private final int limit;
    private final ArrayDeque<int[]> fifo = new ArrayDeque<>();   // stored packets, oldest first
    private final Set<String> stored = new HashSet<>();          // the same packets, for duplicate checks
    private final Map<Integer, List<Integer>> times = new HashMap<>();  // per destination: arrival order, so sorted
    private final Map<Integer, Integer> head = new HashMap<>();  // per destination: how many have left

    public Router(int memoryLimit) {
        limit = memoryLimit;
    }

    public boolean addPacket(int source, int destination, int timestamp) {
        String key = keyOf(source, destination, timestamp);
        if (stored.contains(key)) return false;
        if (fifo.size() == limit) removeOldest();
        fifo.addLast(new int[]{source, destination, timestamp});
        stored.add(key);
        times.computeIfAbsent(destination, d -> new ArrayList<>()).add(timestamp);
        return true;
    }

    public List<Integer> forwardPacket() {
        if (fifo.isEmpty()) return new ArrayList<>();
        int[] p = removeOldest();
        return new ArrayList<>(Arrays.asList(p[0], p[1], p[2]));
    }

    public int getCount(int destination, int startTime, int endTime) {
        List<Integer> t = times.get(destination);
        if (t == null) return 0;
        int h = head.getOrDefault(destination, 0);
        return upperBound(t, h, endTime) - lowerBound(t, h, startTime);
    }

    private int[] removeOldest() {
        int[] p = fifo.pollFirst();
        stored.remove(keyOf(p[0], p[1], p[2]));
        head.put(p[1], head.getOrDefault(p[1], 0) + 1);
        return p;
    }

    private static String keyOf(int source, int destination, int timestamp) {
        return source + "," + destination + "," + timestamp;
    }

    // First index at or after from whose value is at least x.
    private static int lowerBound(List<Integer> t, int from, int x) {
        int lo = from, hi = t.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (t.get(mid) < x) lo = mid + 1; else hi = mid;
        }
        return lo;
    }

    // First index at or after from whose value is greater than x.
    private static int upperBound(List<Integer> t, int from, int x) {
        int lo = from, hi = t.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (t.get(mid) <= x) lo = mid + 1; else hi = mid;
        }
        return lo;
    }
}
