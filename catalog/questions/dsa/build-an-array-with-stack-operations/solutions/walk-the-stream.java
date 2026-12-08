class Solution {
    public List<String> buildArray(int[] target, int n) {
        // n is not needed: reading stops at the last target value.
        List<String> ops = new ArrayList<>();
        int want = 0;
        for (int x = 1; x <= target[target.length - 1]; x++) {
            ops.add("Push");
            if (x == target[want]) {
                want++;
            } else {
                ops.add("Pop");
            }
        }
        return ops;
    }
}
