class NumArray {
    // totals[k] is the sum of the first k numbers, so totals[0] is zero.
    private final int[] totals;

    public NumArray(int[] nums) {
        totals = new int[nums.length + 1];
        for (int i = 0; i < nums.length; i++) {
            totals[i + 1] = totals[i] + nums[i];
        }
    }

    public int sumRange(int left, int right) {
        int upToRight = totals[right + 1];
        int before = totals[left];
        return upToRight - before;
    }
}
