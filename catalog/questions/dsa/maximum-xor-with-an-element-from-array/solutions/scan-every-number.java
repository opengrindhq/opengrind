class Solution {
    public int[] maximizeXor(int[] nums, int[][] queries) {
        int[] answer = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int x = queries[i][0], limit = queries[i][1];
            int best = -1;
            for (int v : nums) {
                if (v <= limit) {
                    int result = v ^ x;
                    best = Math.max(best, result);
                }
            }
            answer[i] = best;
        }
        return answer;
    }
}
