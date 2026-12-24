class SummaryRanges {
    private final List<Integer> values = new ArrayList<>();  // every number, in the order it arrived

    public SummaryRanges() {
    }

    public void addNum(int value) {
        values.add(value);
    }

    public List<List<Integer>> getIntervals() {
        TreeSet<Integer> numbers = new TreeSet<>(values);  // sorted, each number once
        List<List<Integer>> ranges = new ArrayList<>();
        for (int value : numbers) {
            List<Integer> last = ranges.isEmpty() ? null : ranges.get(ranges.size() - 1);
            if (last != null && last.get(1) + 1 == value) {
                last.set(1, value);
            } else {
                ranges.add(new ArrayList<>(List.of(value, value)));
            }
        }
        return ranges;
    }
}
