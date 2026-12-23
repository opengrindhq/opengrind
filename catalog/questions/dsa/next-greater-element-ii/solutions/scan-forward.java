class Solution {
    public int[] nextGreaterElements(int[] nums) {
        int n = nums.length;
        int[] result = new int[n];
        for (int i = 0; i < n; i++) {
            int answer = -1;
            for (int step = 1; step < n; step++) {
                int value = nums[(i + step) % n];
                if (value > nums[i]) {
                    answer = value;
                    break;
                }
            }
            result[i] = answer;
        }
        return result;
    }
}
