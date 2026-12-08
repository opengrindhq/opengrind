class NumArray {
    private final int n;
    private final int[] nums;
    private final int[] tree;

    public NumArray(int[] values) {
        n = values.length;
        nums = values.clone();
        tree = new int[n + 1];
        for (int i = 0; i < n; i++) add(i + 1, nums[i]);
    }

    private void add(int i, int delta) {
        for (; i <= n; i += i & -i) tree[i] += delta;
    }

    private int prefix(int i) {
        int total = 0;
        for (; i > 0; i -= i & -i) total += tree[i];
        return total;
    }

    public void update(int index, int val) {
        add(index + 1, val - nums[index]);
        nums[index] = val;
    }

    public int sumRange(int left, int right) {
        return prefix(right + 1) - prefix(left);
    }
}
