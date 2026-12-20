class Solution {
    public int[] productExceptSelf(int[] nums) {
        int n = nums.length;
        int[] prefix = new int[n];
        int[] suffix = new int[n];
        prefix[0] = 1;
        suffix[n - 1] = 1;
        for (int i = 1; i < n; i++) {
            int j = i - 1;
            prefix[i] = prefix[j] * nums[j];
        }
        for (int i = n - 2; i >= 0; i--) {
            int j = i + 1;
            suffix[i] = suffix[j] * nums[j];
        }
        int[] answer = new int[n];
        for (int i = 0; i < n; i++) {
            answer[i] = prefix[i] * suffix[i];
        }
        return answer;
    }
}
