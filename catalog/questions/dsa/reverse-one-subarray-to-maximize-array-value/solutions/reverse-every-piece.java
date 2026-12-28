class Solution {
    public long maxValueAfterReverse(int[] nums) {
        int n = nums.length;
        long best = 0;
        for (int left = 0; left < n; left++) {
            for (int right = left; right < n; right++) {
                int[] turned = nums.clone();
                for (int i = left; i <= right; i++) turned[i] = nums[left + right - i];
                long score = 0;
                for (int i = 0; i + 1 < n; i++) score += Math.abs(turned[i] - turned[i + 1]);
                best = Math.max(best, score);
            }
        }
        return best;
    }
}
