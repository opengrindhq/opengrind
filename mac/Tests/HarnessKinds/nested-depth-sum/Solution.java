class Solution {
    public int depthSum(List<NestedInteger> items) {
        return total(items, 1);
    }

    private int total(List<NestedInteger> xs, int d) {
        int sum = 0;
        for (NestedInteger x : xs) sum += x.isInteger() ? x.getInteger() * d : total(x.getList(), d + 1);
        return sum;
    }
}
