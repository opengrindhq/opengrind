class Router {
    private final int memoryLimit;
    private final ArrayDeque<int[]> queue = new ArrayDeque<>();  // stored packets, oldest first
    private final Set<String> stored = new HashSet<>();          // the same packets, for duplicate checks
    private final Map<Integer, List<Integer>> times = new HashMap<>();  // per destination: arrival order, so sorted
    private final Map<Integer, Integer> head = new HashMap<>();  // per destination: how many have left

    public Router(int memoryLimit) {
        this.memoryLimit = memoryLimit;
    }

    public boolean addPacket(int source, int destination, int timestamp) {
        String key = keyOf(source, destination, timestamp);
        if (stored.contains(key)) return false;
        if (queue.size() == memoryLimit) removeOldest();
        queue.addLast(new int[]{source, destination, timestamp});
        stored.add(key);
        times.computeIfAbsent(destination, d -> new ArrayList<>()).add(timestamp);
        return true;
    }

    public List<Integer> forwardPacket() {
        if (queue.isEmpty()) return new ArrayList<>();
        int[] p = removeOldest();
        return new ArrayList<>(Arrays.asList(p[0], p[1], p[2]));
    }

    public int getCount(int destination, int startTime, int endTime) {
        List<Integer> own = times.get(destination);
        if (own == null) return 0;
        int gone = head.getOrDefault(destination, 0);
        int first = lowerBound(own, gone, startTime);  // first time still stored that is in the range
        int after = upperBound(own, gone, endTime);    // first time past the range
        return after - first;
    }

    private int[] removeOldest() {
        int[] p = queue.pollFirst();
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
