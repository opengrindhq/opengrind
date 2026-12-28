class FrequencyTracker {
    private final Map<Integer, Integer> count = new HashMap<>();  // number -> how many copies it has

    public FrequencyTracker() {}

    public void add(int number) {
        count.merge(number, 1, Integer::sum);
    }

    public void deleteOne(int number) {
        int copies = count.getOrDefault(number, 0);
        if (copies > 0) count.put(number, copies - 1);
    }

    public boolean hasFrequency(int frequency) {
        for (int copies : count.values()) {
            if (copies == frequency) return true;
        }
        return false;
    }
}
