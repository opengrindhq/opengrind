class Solution {
    private boolean isNice(int[] nums, int start, int end) {
        for (int a = start; a <= end; a++)
            for (int b = a + 1; b <= end; b++)
                if ((nums[a] & nums[b]) != 0) return false;
        return true;
    }

    public int longestNiceSubarray(int[] nums) {
        int best = 0, n = nums.length;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                boolean nice = isNice(nums, start, end);
                if (nice) {
                    int length = end - start + 1;
                    best = Math.max(best, length);
                }
            }
        }
        return best;
    }
}
