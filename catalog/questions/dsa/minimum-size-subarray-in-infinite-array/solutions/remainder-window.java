class Solution {
    public int minSizeSubarray(int[] nums, int target) {
        int n = nums.length;
        long total = 0;
        for (int x : nums) {
            total += x;
        }
        long full = target / total;
        long rest = target % total;
        if (rest == 0) {
            return (int) (full * n);
        }
        long best = -1;
        long window = 0;
        int left = 0;
        for (int right = 0; right < 2 * n; right++) {
            window += nums[right % n];
            while (window > rest) {
                window -= nums[left % n];
                left++;
            }
            if (window == rest) {
                long length = right - left + 1;
                if (best < 0 || length < best) {
                    best = length;
                }
            }
        }
        return best < 0 ? -1 : (int) (full * n + best);
    }
}
