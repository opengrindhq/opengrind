class Solution {
    public int[] sortRotated(int[] nums) {
        int n = nums.length;
        int start = 0;
        for (int i = 1; i < n; i++) {
            if (nums[i] < nums[i - 1]) {
                start = i;
                break;
            }
        }
        int[] out = new int[n];
        for (int i = 0; i < n; i++) {
            out[i] = nums[(start + i) % n];
        }
        return out;
    }
}
