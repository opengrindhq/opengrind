class Solution {
    public boolean findSubarrays(int[] nums) {
        Set<Long> seen = new HashSet<>();
        for (int i = 0; i + 1 < nums.length; i++) {
            long left = nums[i];
            long right = nums[i + 1];
            long total = left + right;
            if (seen.contains(total)) {
                return true;
            }
            seen.add(total);
        }
        return false;
    }
}
