class NestedIterator {
    private final List<NestedInteger> root;
    private int pos = 0; // how many integers have been returned

    public NestedIterator(List<NestedInteger> nestedList) {
        root = nestedList;
    }

    public boolean hasNext() {
        return pos < flatten().size();
    }

    public int next() {
        return flatten().get(pos++);
    }

    private List<Integer> flatten() {
        List<Integer> values = new ArrayList<>();
        walk(root, values);
        return values;
    }

    private static void walk(List<NestedInteger> items, List<Integer> values) {
        for (NestedInteger item : items) {
            if (item.isInteger()) values.add(item.getInteger());
            else walk(item.getList(), values);
        }
    }
}
