class TimeMap {
    private final Map<String, List<Integer>> times = new HashMap<>();   // timestamps, in the order they were set (always increasing)
    private final Map<String, List<String>> values = new HashMap<>();  // values, in the same order

    public TimeMap() {
    }

    public void set(String key, String value, int timestamp) {
        times.computeIfAbsent(key, k -> new ArrayList<>()).add(timestamp);
        values.computeIfAbsent(key, k -> new ArrayList<>()).add(value);
    }

    public String get(String key, int timestamp) {
        if (!times.containsKey(key)) return "";
        List<Integer> times = this.times.get(key);
        List<String> values = this.values.get(key);
        // Every time before lo is at or before the query. Every time from hi on is after it.
        int lo = 0, hi = times.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            int stamp = times.get(mid);
            if (stamp <= timestamp) lo = mid + 1;
            else hi = mid;
        }
        return lo > 0 ? values.get(lo - 1) : "";
    }
}
