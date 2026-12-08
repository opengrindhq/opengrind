class Solution {
    public int depthWeightedSum(List<NestedInteger> nestedList) {
        return walk(nestedList, 1);
    }

    private int walk(List<NestedInteger> items, int depth) {
        int total = 0;
        for (NestedInteger item : items) {
            total += item.isInteger() ? item.getInteger() * depth : walk(item.getList(), depth + 1);
        }
        return total;
    }
}
