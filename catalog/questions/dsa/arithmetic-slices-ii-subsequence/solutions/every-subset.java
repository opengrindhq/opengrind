class Solution {
    public int numberOfArithmeticSlices(int[] nums) {
        int n = nums.length;
        int count = 0;
        // Try every set of at least three positions, and keep the ones whose values are in equal steps.
        for (int size = 3; size <= n; size++) {
            int[] picked = new int[size];
            for (int k = 0; k < size; k++) {
                picked[k] = k;
            }
            do {
                if (equalSteps(nums, picked)) {
                    count++;
                }
            } while (nextSet(picked, n));
        }
        return count;
    }

    private boolean equalSteps(int[] nums, int[] picked) {
        long first = (long) nums[picked[1]] - nums[picked[0]];
        for (int k = 1; k + 1 < picked.length; k++) {
            long step = (long) nums[picked[k + 1]] - nums[picked[k]];
            if (step != first) {
                return false;
            }
        }
        return true;
    }

    // Move to the next set of positions of the same size, or return false after the last one.
    private boolean nextSet(int[] picked, int n) {
        int size = picked.length;
        int k = size - 1;
        while (k >= 0 && picked[k] == n - size + k) {
            k--;
        }
        if (k < 0) {
            return false;
        }
        picked[k]++;
        for (int later = k + 1; later < size; later++) {
            picked[later] = picked[later - 1] + 1;
        }
        return true;
    }
}
