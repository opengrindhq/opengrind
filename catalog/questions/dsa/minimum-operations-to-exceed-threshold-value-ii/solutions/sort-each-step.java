class Solution {
    public int minOperations(int[] nums, int k) {
        long[] values = new long[nums.length];
        for (int i = 0; i < nums.length; i++) values[i] = nums[i];
        Arrays.sort(values);
        int ops = 0;
        while (values[0] < k) {
            long x = values[0], y = values[1];
            long merged = 2 * x + y;
            long[] changed = new long[values.length - 1];
            for (int i = 2; i < values.length; i++) changed[i - 2] = values[i];
            changed[changed.length - 1] = merged;
            Arrays.sort(changed);
            values = changed;
            ops++;
        }
        return ops;
    }
}
