class Solution {
    public boolean canSplitAfterRemoval(int[] nums) {
        int n = nums.length;
        for (int r = 0; r < n; r++) {
            int[] kept = new int[n - 1];
            for (int i = 0; i < n - 1; i++) kept[i] = i < r ? nums[i] : nums[i + 1];
            long[] sums = new long[n - 1]; // sums[i]: the sum of the first i + 1 values kept
            long running = 0;
            for (int i = 0; i < n - 1; i++) {
                running += kept[i];
                sums[i] = running;
            }
            long rest = running;
            for (int size = 1; size <= n - 2; size++) { // the first part holds this many values
                long first = sums[size - 1];
                long second = rest - first;
                if (first == second) return true;
            }
        }
        return false;
    }
}
