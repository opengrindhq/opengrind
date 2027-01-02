class Solution {
    public long[] maximumSegmentSum(int[] nums, int[] removeQueries) {
        int n = nums.length;
        boolean[] removed = new boolean[n];
        long[] sums = new long[n];  // the running sum at each position
        long[] answer = new long[n];
        for (int i = 0; i < n; i++) {
            int index = removeQueries[i];
            removed[index] = true;
            long best = 0, run = 0;
            for (int k = 0; k < n; k++) {
                if (removed[k]) {
                    run = 0;  // a gap ends the segment
                } else {
                    run += nums[k];
                }
                sums[k] = run;
                best = Math.max(best, run);
            }
            answer[i] = best;
        }
        return answer;
    }
}
