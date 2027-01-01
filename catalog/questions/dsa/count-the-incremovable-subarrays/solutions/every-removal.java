class Solution {
    public long incremovableSubarrayCount(int[] nums) {
        int n = nums.length;
        long total = 0;
        for (int i = 0; i < n; i++) {
            int works = 0;
            for (int j = i; j < n; j++) {
                // Remove nums[i..j], then check that every kept value is above the one before it.
                int[] kept = new int[n - (j - i + 1)];
                System.arraycopy(nums, 0, kept, 0, i);
                System.arraycopy(nums, j + 1, kept, i, n - 1 - j);
                boolean rises = true;
                for (int k = 1; k < kept.length; k++) {
                    if (kept[k - 1] >= kept[k]) {
                        rises = false;
                        break;
                    }
                }
                if (rises) works++;
            }
            total += works;
        }
        return total;
    }
}
