class Solution {
    public int maxScore(int[] nums) {
        int total = 0;
        for (int x : nums) total += x;
        int size = nums.length % 2 == 1 ? 1 : 2;  // how many elements stay at the end
        int smallest = 0;
        for (int start = 0; start + size <= nums.length; start++) {
            int end = start + size - 1;
            int block = nums[start];
            if (size == 2) block += nums[end];
            if (start == 0 || block < smallest) smallest = block;
        }
        return total - smallest;
    }
}
