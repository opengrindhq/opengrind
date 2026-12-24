class Solution {
    public int minAbsDifference(int[] nums, int goal) {
        int half = nums.length / 2;
        long[] left = subsetSums(nums, 0, half);
        long[] right = subsetSums(nums, half, nums.length);
        Arrays.sort(left);
        Arrays.sort(right);
        long best = Math.abs((long) goal);
        int i = 0, j = right.length - 1;
        while (i < left.length && j >= 0) {
            long fromLeft = left[i], fromRight = right[j];
            long total = fromLeft + fromRight;
            long gap = Math.abs(total - goal);
            best = Math.min(best, gap);
            if (total < goal) {
                i++;
            } else if (total > goal) {
                j--;
            } else {
                break;
            }
        }
        return (int) best;
    }

    // Every subset sum of nums[from..to).
    private long[] subsetSums(int[] nums, int from, int to) {
        long[] sums = new long[1 << (to - from)];
        int size = 1;
        for (int i = from; i < to; i++) {
            for (int j = 0; j < size; j++) sums[size + j] = sums[j] + nums[i];
            size *= 2;
        }
        return sums;
    }
}
