class Solution {
    public long countAlternatingSubarrays(int[] nums) {
        long total = 0;
        for (int start = 0; start < nums.length; start++) {
            int end = start;
            total++;
            while (end + 1 < nums.length && nums[end + 1] != nums[end]) {
                end++;
                total++;
            }
        }
        return total;
    }
}
