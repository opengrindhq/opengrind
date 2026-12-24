class MapSum {
    private final Map<String, Integer> items = new LinkedHashMap<>();

    public MapSum() {}

    public void insert(String key, int val) {
        items.put(key, val);
    }

    public int sum(String prefix) {
        int total = 0;
        for (Map.Entry<String, Integer> item : items.entrySet()) {
            String key = item.getKey();
            int val = item.getValue();
            if (key.startsWith(prefix)) {
                total += val;
            }
        }
        return total;
    }
}
