class Solution {
    public int constrainedSubsetSum(int[] nums, int k) {
        int n = nums.length;
        int[] bestEnding = new int[n]; // bestEnding[i]: the largest sum of a valid subsequence whose last pick is i
        int answer = nums[0];
        for (int i = 0; i < n; i++) {
            int start = Math.max(0, i - k); // the furthest earlier pick in reach
            int carried = 0; // starting fresh at i carries nothing
            for (int j = start; j < i; j++) {
                carried = Math.max(carried, bestEnding[j]);
            }
            bestEnding[i] = nums[i] + carried;
            answer = Math.max(answer, bestEnding[i]);
        }
        return answer;
    }
}
