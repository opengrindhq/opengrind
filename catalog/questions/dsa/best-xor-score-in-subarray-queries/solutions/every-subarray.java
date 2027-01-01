class Solution {
    public int[] maximumSubarrayXor(int[] nums, int[][] queries) {
        int[] answer = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int lo = queries[q][0], hi = queries[q][1];
            int best = 0;
            for (int start = lo; start <= hi; start++) {
                int[] scores = new int[hi - start + 1]; // the score of every subarray that begins at start
                for (int end = start; end <= hi; end++) {
                    // Apply the rounds literally to this subarray until one number is left.
                    int[] values = Arrays.copyOfRange(nums, start, end + 1);
                    for (int left = values.length; left > 1; left--) {
                        for (int i = 0; i + 1 < left; i++) {
                            values[i] ^= values[i + 1];
                        }
                    }
                    scores[end - start] = values[0];
                }
                for (int score : scores) {
                    best = Math.max(best, score);
                }
            }
            answer[q] = best;
        }
        return answer;
    }
}
