class Solution {
    public int longestShrinkingSubsequence(int[] nums) {
        int n = nums.length;
        // length[i][j]: longest chain whose last two picks are positions i and j.
        int[][] length = new int[n][n];
        int answer = Math.min(n, 2);
        for (int j = 0; j < n; j++) {
            for (int i = 0; i < j; i++) {
                int gap = Math.abs(nums[j] - nums[i]);
                int chain = 2;
                for (int k = 0; k < i; k++) {
                    if (Math.abs(nums[i] - nums[k]) >= gap) chain = Math.max(chain, length[k][i] + 1);
                }
                length[i][j] = chain;
                answer = Math.max(answer, chain);
            }
        }
        return answer;
    }
}
