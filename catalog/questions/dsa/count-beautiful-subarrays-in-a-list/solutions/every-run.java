class Solution {
    public long beautifulSubarrays(int[] nums) {
        long count = 0;
        for (int start = 0; start < nums.length; start++) {
            int running = 0;
            for (int end = start; end < nums.length; end++) {
                running ^= nums[end]; // the XOR of the run from start to end
                if (running == 0) count++;
            }
        }
        return count;
    }
}
