class FrequencyTracker {
    private final Map<Integer, Integer> count = new HashMap<>();       // number -> copies it has
    private final Map<Integer, Integer> numbersWith = new HashMap<>(); // copies -> numbers with that many

    public FrequencyTracker() {}

    public void add(int number) {
        int old = count.getOrDefault(number, 0);
        if (old > 0) numbersWith.merge(old, -1, Integer::sum);
        count.put(number, old + 1);
        numbersWith.merge(old + 1, 1, Integer::sum);
    }

    public void deleteOne(int number) {
        if (!count.containsKey(number)) return;
        int old = count.get(number);
        numbersWith.merge(old, -1, Integer::sum);
        if (old > 1) {
            count.put(number, old - 1);
            numbersWith.merge(old - 1, 1, Integer::sum);
        } else {
            count.remove(number);
        }
    }

    public boolean hasFrequency(int frequency) {
        return numbersWith.getOrDefault(frequency, 0) > 0;
    }
}
