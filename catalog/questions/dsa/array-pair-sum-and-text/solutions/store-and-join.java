class ArrayWrapper {
    private final int[] nums;

    public ArrayWrapper(int[] nums) {
        this.nums = nums;
    }

    public int add(int[] other) {
        int total = 0;
        for (int x : nums) total += x;
        for (int x : other) total += x;
        return total;
    }

    @Override
    public String toString() {
        StringBuilder text = new StringBuilder("[");
        for (int i = 0; i < nums.length; i++) {
            if (i > 0) text.append(',');
            text.append(nums[i]);
        }
        return text.append(']').toString();
    }
}
