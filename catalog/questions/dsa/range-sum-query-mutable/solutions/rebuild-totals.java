class NumArray {
    private final int[] nums;
    private final int[] totals;

    public NumArray(int[] values) {
        nums = values.clone();
        totals = new int[nums.length];
        rebuild();
    }

    private void rebuild() {
        int running = 0;
        for (int i = 0; i < nums.length; i++) {
            running += nums[i];
            totals[i] = running;
        }
    }

    public void update(int index, int val) {
        nums[index] = val;
        rebuild();
    }

    public int sumRange(int left, int right) {
        int upToRight = totals[right];
        int before = left > 0 ? totals[left - 1] : 0;
        return upToRight - before;
    }
}
