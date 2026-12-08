class Solution {
    public int[] constructTransformedArray(int[] nums) {
        int n = nums.length;
        int[] result = new int[n];
        for (int i = 0; i < n; i++) {
            // Adding n before the second remainder keeps the landing position non-negative.
            int landing = ((i + nums[i]) % n + n) % n;
            result[i] = nums[landing];
        }
        return result;
    }
}
