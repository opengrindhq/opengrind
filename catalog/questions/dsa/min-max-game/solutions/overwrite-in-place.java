class Solution {
    public int minMaxGame(int[] nums) {
        int pairs = nums.length;
        while (pairs > 1) {
            pairs /= 2;
            for (int i = 0; i < pairs; i++) {
                int left = nums[2 * i], right = nums[2 * i + 1];
                int parity = i % 2;
                nums[i] = parity == 0 ? Math.min(left, right) : Math.max(left, right);
            }
        }
        return nums[0];
    }
}
