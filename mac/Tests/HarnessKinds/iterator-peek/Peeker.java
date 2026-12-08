class Peeker {
    private final Iterator<Integer> it;
    private Integer ahead;

    public Peeker(Iterator<Integer> it) {
        this.it = it;
        ahead = it.hasNext() ? it.next() : null;
    }

    public Integer peek() {
        return ahead;
    }

    public Integer next() {
        Integer value = ahead;
        ahead = it.hasNext() ? it.next() : null;
        return value;
    }

    public boolean hasNext() {
        return ahead != null;
    }
}
