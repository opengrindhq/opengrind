class ArrayWrapper {
    private final int[] nums;

    public ArrayWrapper(int[] nums) {
        this.nums = nums;
    }

    public int add(int[] other) {
        int own = 0, theirs = 0;
        for (int x : nums) own += x;
        for (int x : other) theirs += x;
        return own + theirs;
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
