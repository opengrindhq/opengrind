class PeekingIterator {
    private final List<Integer> values = new ArrayList<>();
    private int pos = 0;

    // Drain the iterator into a list once, then walk the list with a position.
    public PeekingIterator(Iterator<Integer> iterator) {
        while (iterator.hasNext()) values.add(iterator.next());
    }

    public int peek() {
        return values.get(pos);
    }

    public int next() {
        int value = values.get(pos);
        pos += 1;
        return value;
    }

    public boolean hasNext() {
        return pos < values.size();
    }
}
