class NestedIterator {
    private final Deque<List<NestedInteger>> lists = new ArrayDeque<>();
    private final Deque<int[]> positions = new ArrayDeque<>();

    public NestedIterator(List<NestedInteger> nestedList) {
        lists.push(nestedList);
        positions.push(new int[]{0});
    }

    public boolean hasNext() {
        while (!lists.isEmpty()) {
            List<NestedInteger> items = lists.peek();
            int[] at = positions.peek();
            if (at[0] == items.size()) {
                lists.pop();
                positions.pop();
                continue;
            }
            NestedInteger item = items.get(at[0]);
            if (item.isInteger()) return true;
            at[0]++;
            lists.push(item.getList());
            positions.push(new int[]{0});
        }
        return false;
    }

    public int next() {
        hasNext();
        List<NestedInteger> items = lists.peek();
        int[] at = positions.peek();
        return items.get(at[0]++).getInteger();
    }
}
