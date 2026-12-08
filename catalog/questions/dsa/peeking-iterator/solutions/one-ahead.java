class PeekingIterator {
    private final Iterator<Integer> it;
    // The value next() will return, read ahead of time; null once the iterator is empty.
    private Integer ahead;

    public PeekingIterator(Iterator<Integer> iterator) {
        it = iterator;
        ahead = it.hasNext() ? it.next() : null;
    }

    public int peek() {
        return ahead;
    }

    public int next() {
        int value = ahead;
        ahead = it.hasNext() ? it.next() : null;
        return value;
    }

    public boolean hasNext() {
        return ahead != null;
    }
}
