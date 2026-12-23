class TimeMap {
    private record Entry(int stamp, String stored) {}

    private final Map<String, List<Entry>> history = new HashMap<>();  // each key's entries, oldest first

    public TimeMap() {
    }

    public void set(String key, String value, int timestamp) {
        history.computeIfAbsent(key, k -> new ArrayList<>()).add(new Entry(timestamp, value));
    }

    public String get(String key, int timestamp) {
        List<Entry> entries = history.getOrDefault(key, List.of());
        // Walk back from the newest entry until one is not too late.
        for (int i = entries.size() - 1; i >= 0; i--) {
            int stamp = entries.get(i).stamp();
            if (stamp <= timestamp) return entries.get(i).stored();
        }
        return "";
    }
}
