class NestedIterator {
    private final List<Integer> out = new ArrayList<>();

    public NestedIterator(List<NestedInteger> nestedList) {
        go(nestedList);
        Collections.reverse(out);
    }

    private void go(List<NestedInteger> xs) {
        for (NestedInteger x : xs) {
            if (x.isInteger()) out.add(x.getInteger());
            else go(x.getList());
        }
    }

    public int next() {
        return out.remove(out.size() - 1);
    }

    public boolean hasNext() {
        return !out.isEmpty();
    }
}
