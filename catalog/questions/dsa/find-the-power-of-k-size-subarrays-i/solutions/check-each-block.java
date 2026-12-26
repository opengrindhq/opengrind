class Solution {
    public int[] resultsArray(int[] nums, int k) {
        int[] result = new int[nums.length - k + 1];
        for (int start = 0; start < result.length; start++) {
            int end = start + k - 1;
            int score = nums[end];
            for (int i = start + 1; i <= end; i++) {
                int step = nums[i] - nums[i - 1];
                if (step != 1) {
                    score = -1;
                    break;
                }
            }
            result[start] = score;
        }
        return result;
    }
}
