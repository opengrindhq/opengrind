class Solution {
    private int smallestUnmarked(int[] nums, boolean[] marked) {
        int best = -1;
        for (int i = 0; i < nums.length; i++) {
            if (!marked[i] && (best == -1 || nums[i] < nums[best])) best = i;
        }
        return best;
    }

    public long[] unmarkedSumArray(int[] nums, int[][] queries) {
        boolean[] marked = new boolean[nums.length];
        long total = 0;
        for (int x : nums) total += x;
        long[] answer = new long[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int index = queries[q][0];
            int k = queries[q][1];
            if (!marked[index]) {
                marked[index] = true;
                total -= nums[index];
            }
            int taken = 0;
            while (taken < k) {
                int pick = smallestUnmarked(nums, marked);
                if (pick == -1) break;
                marked[pick] = true;
                total -= nums[pick];
                taken++;
            }
            answer[q] = total;
        }
        return answer;
    }
}
