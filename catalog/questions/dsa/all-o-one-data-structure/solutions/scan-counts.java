class AllOne {
    private final Map<String, Integer> counts = new HashMap<>();  // key -> its count

    public AllOne() {
    }

    public void inc(String key) {
        counts.put(key, counts.getOrDefault(key, 0) + 1);
    }

    public void dec(String key) {
        counts.put(key, counts.get(key) - 1);
        if (counts.get(key) == 0) counts.remove(key);
    }

    public String getMaxKey() {
        String best = "";
        int highest = 0;
        for (Map.Entry<String, Integer> entry : counts.entrySet()) {
            String stored = entry.getKey();
            int count = entry.getValue();
            if (count > highest) {
                best = stored;
                highest = count;
            }
        }
        return best;
    }

    public String getMinKey() {
        String best = "";
        int lowest = Integer.MAX_VALUE;
        for (Map.Entry<String, Integer> entry : counts.entrySet()) {
            String stored = entry.getKey();
            int count = entry.getValue();
            if (count < lowest) {
                best = stored;
                lowest = count;
            }
        }
        return best;
    }
}
