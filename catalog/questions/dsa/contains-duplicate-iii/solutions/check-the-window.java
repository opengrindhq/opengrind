class Solution {
    public boolean containsNearbyAlmostDuplicate(int[] nums, int indexDiff, int valueDiff) {
        for (int i = 0; i < nums.length; i++) {
            for (int j = Math.max(0, i - indexDiff); j < i; j++) {
                long gap = Math.abs((long) nums[i] - nums[j]);
                if (gap <= valueDiff) return true;
            }
        }
        return false;
    }
}
