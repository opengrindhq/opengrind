class StreamSet {
    private List<Integer> items = new ArrayList<>();

    public void add(int value) {
        items.add(value);
    }

    public boolean contains(int value) {
        for (int item : items) {
            if (item == value) return true;
        }
        return false;
    }
}
