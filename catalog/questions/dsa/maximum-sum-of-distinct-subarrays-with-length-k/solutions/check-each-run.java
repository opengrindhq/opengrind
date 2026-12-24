class Solution {
    public long maximumSubarraySum(int[] nums, int k) {
        long best = 0;
        for (int start = 0; start + k <= nums.length; start++) {
            Set<Integer> run = new HashSet<>();
            long total = 0;
            for (int i = start; i < start + k; i++) {
                run.add(nums[i]);
                total += nums[i];
            }
            int different = run.size();
            if (different == k) best = Math.max(best, total);
        }
        return best;
    }
}
