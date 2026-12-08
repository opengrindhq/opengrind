class Solution {
    public long countSubarrays(int[] nums, int k) {
        int top = nums[0];
        for (int x : nums) top = Math.max(top, x);
        int[] positions = new int[nums.length];
        int size = 0;
        long total = 0;
        for (int end = 0; end < nums.length; end++) {
            if (nums[end] == top) positions[size++] = end;
            if (size >= k) total += positions[size - k] + 1;
        }
        return total;
    }
}
