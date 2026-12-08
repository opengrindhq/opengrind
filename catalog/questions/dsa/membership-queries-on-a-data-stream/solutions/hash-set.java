class StreamSet {
    private Set<Integer> seen = new HashSet<>();

    public void add(int value) {
        seen.add(value);
    }

    public boolean contains(int value) {
        return seen.contains(value);
    }
}
