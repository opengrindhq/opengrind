class Solution {
    public int inverseWeightSum(List<NestedInteger> nestedList) {
        int unweighted = 0;
        int total = 0;
        List<NestedInteger> level = nestedList;
        while (!level.isEmpty()) {
            List<NestedInteger> below = new ArrayList<>();
            for (NestedInteger item : level) {
                if (item.isInteger()) {
                    unweighted += item.getInteger();
                } else {
                    below.addAll(item.getList());
                }
            }
            total += unweighted;
            level = below;
        }
        return total;
    }
}
