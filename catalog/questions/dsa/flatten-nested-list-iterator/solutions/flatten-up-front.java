class NestedIterator {
    private final List<Integer> values = new ArrayList<>();

    public NestedIterator(List<NestedInteger> nestedList) {
        walk(nestedList);
        Collections.reverse(values);
    }

    public boolean hasNext() {
        return !values.isEmpty();
    }

    public int next() {
        return values.remove(values.size() - 1);
    }

    private void walk(List<NestedInteger> items) {
        for (NestedInteger item : items) {
            if (item.isInteger()) values.add(item.getInteger());
            else walk(item.getList());
        }
    }
}
