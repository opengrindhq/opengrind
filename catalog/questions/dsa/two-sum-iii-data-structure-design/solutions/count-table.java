class TwoSum {
    private final Map<Long, Integer> counts = new HashMap<>();

    public void add(int number) {
        counts.merge((long) number, 1, Integer::sum);
    }

    public boolean find(int value) {
        for (Map.Entry<Long, Integer> e : counts.entrySet()) {
            long x = e.getKey();
            long y = (long) value - x;  // long, so value minus x cannot overflow
            if (y == x) {
                if (e.getValue() >= 2) return true;
            } else if (counts.containsKey(y)) {
                return true;
            }
        }
        return false;
    }
}
