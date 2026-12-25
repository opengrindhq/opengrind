class Solution {
    public int[] getSumAbsoluteDifferences(int[] nums) {
        int n = nums.length;
        int[] result = new int[n];
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            int total = 0;
            for (int y : nums) {
                total += Math.abs(x - y);
            }
            result[i] = total;
        }
        return result;
    }
}
