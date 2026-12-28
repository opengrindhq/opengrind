class Solution {
    public int maxNonOverlapping(int[] nums, int target) {
        int free = 0;
        int count = 0;
        for (int end = 0; end < nums.length; end++) {
            long total = 0;
            for (int start = end; start >= free; start--) {
                total += nums[start];
                if (total == target) {
                    count++;
                    free = end + 1;
                    break;
                }
            }
        }
        return count;
    }
}
