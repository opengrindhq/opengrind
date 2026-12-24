class SummaryRanges {
    // Maps the first number of each range to its last number. Ranges never overlap or touch.
    private final TreeMap<Integer, Integer> ranges = new TreeMap<>();

    public SummaryRanges() {
    }

    public void addNum(int value) {
        Map.Entry<Integer, Integer> below = ranges.floorEntry(value);
        if (below != null && below.getValue() >= value) {
            return;  // already covered
        }
        boolean joinsBelow = below != null && below.getValue() + 1 == value;
        Map.Entry<Integer, Integer> above = ranges.higherEntry(value);
        boolean joinsAbove = above != null && above.getKey() == value + 1;
        if (joinsBelow && joinsAbove) {
            ranges.put(below.getKey(), above.getValue());
            ranges.remove(above.getKey());
        } else if (joinsBelow) {
            ranges.put(below.getKey(), value);
        } else if (joinsAbove) {
            int last = above.getValue();
            ranges.remove(above.getKey());
            ranges.put(value, last);
        } else {
            ranges.put(value, value);
        }
    }

    public List<List<Integer>> getIntervals() {
        List<List<Integer>> result = new ArrayList<>();
        for (Map.Entry<Integer, Integer> entry : ranges.entrySet()) {
            result.add(List.of(entry.getKey(), entry.getValue()));
        }
        return result;
    }
}
