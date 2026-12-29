class Solution {
    public int minSizeSubarray(int[] nums, int target) {
        int n = nums.length;
        long total = 0;
        for (int value : nums) {
            total += value;
        }
        int full = (int) (target / total);
        int rest = (int) (target % total);
        if (rest == 0) {
            return full * n;
        }
        int best = -1;
        int left = 0;
        long window = 0;
        for (int right = 0; right < 2 * n; right++) {
            window += nums[right % n];
            while (window > rest) {
                window -= nums[left % n];
                left++;
            }
            if (window == rest) {
                int length = right - left + 1;
                if (best == -1 || length < best) {
                    best = length;
                }
            }
        }
        return best == -1 ? -1 : full * n + best;
    }
}
