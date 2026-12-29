class Solution {
    public int[] sortRotated(int[] nums) {
        int n = nums.length;
        int start = 0;
        for (int i = 1; i < n; i++) {
            int before = nums[i - 1];
            int value = nums[i];
            if (value < before) {
                start = i;
                break;
            }
        }
        int[] out = new int[n];
        for (int k = 0; k < n; k++) {
            int goal = start + k;
            int place = goal % n;
            int value = nums[place];
            out[k] = value;
        }
        return out;
    }
}
