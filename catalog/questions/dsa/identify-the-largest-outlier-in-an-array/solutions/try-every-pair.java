class Solution {
    public int getLargestOutlier(int[] nums) {
        long total = 0;
        for (int x : nums) total += x;
        int n = nums.length;
        boolean found = false;
        int best = 0;
        for (int a = 0; a < n; a++) {
            for (int b = 0; b < n; b++) {
                if (a == b) continue;
                // The sum element is nums[a], the outlier is nums[b], and everything else must add up to nums[a].
                long rest = total - nums[a] - nums[b];
                if (rest == nums[a]) {
                    if (!found || nums[b] > best) {
                        best = nums[b];
                        found = true;
                    }
                }
            }
        }
        return best;
    }
}
