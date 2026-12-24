class TwoSum {
    private final Map<Long, Integer> counts = new HashMap<>();

    public void add(int number) {
        counts.merge((long) number, 1, Integer::sum);
    }

    public boolean find(int value) {
        for (Map.Entry<Long, Integer> e : counts.entrySet()) {
            long x = e.getKey();
            long partner = (long) value - x;  // long, so value minus x cannot overflow
            if (partner == x) {
                int copies = e.getValue();
                if (copies >= 2) return true;
            } else if (counts.containsKey(partner)) {
                return true;
            }
        }
        return false;
    }
}
