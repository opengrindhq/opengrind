class LogSystem {
    private static final List<String> LEVELS =
        Arrays.asList("Year", "Month", "Day", "Hour", "Minute", "Second");

    private final List<Integer> ids = new ArrayList<>();
    private final List<String> stamps = new ArrayList<>();

    private static int[] fields(String ts, int keep) {
        String[] parts = ts.split(":");
        int[] numbers = new int[keep];
        for (int i = 0; i < keep; i++) numbers[i] = Integer.parseInt(parts[i]);
        return numbers;
    }

    // Negative when a is earlier than b, 0 when they tie, positive when a is later.
    private static int compare(int[] a, int[] b) {
        for (int i = 0; i < a.length; i++) {
            if (a[i] != b[i]) return a[i] - b[i];
        }
        return 0;
    }

    public LogSystem() {}

    public void put(int id, String timestamp) {
        ids.add(id);
        stamps.add(timestamp);
    }

    public int[] retrieve(String start, String end, String granularity) {
        int keep = LEVELS.indexOf(granularity) + 1;
        int[] lo = fields(start, keep), hi = fields(end, keep);
        List<Integer> found = new ArrayList<>();
        for (int i = 0; i < ids.size(); i++) {
            int[] key = fields(stamps.get(i), keep);
            if (compare(lo, key) <= 0 && compare(key, hi) <= 0) found.add(ids.get(i));
        }
        int[] result = new int[found.size()];
        for (int i = 0; i < result.length; i++) result[i] = found.get(i);
        Arrays.sort(result);
        return result;
    }
}
