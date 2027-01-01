class Solution {
    public int returnToBoundaryCount(int[] nums) {
        int count = 0;
        for (int made = 1; made <= nums.length; made++) {
            int position = 0;
            // Walk the first `made` moves again from the boundary.
            for (int i = 0; i < made; i++) {
                position += nums[i];
            }
            if (position == 0) count++;
        }
        return count;
    }
}
