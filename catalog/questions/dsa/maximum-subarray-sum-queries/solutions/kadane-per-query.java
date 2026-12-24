class Solution {
    public long[] maxSubarrayQueries(int[] arr, int[][] queries) {
        long[] answers = new long[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int l = queries[q][0], r = queries[q][1];
            long cur = arr[l], best = arr[l];
            for (int i = l + 1; i <= r; i++) {
                cur = Math.max(arr[i], cur + arr[i]);
                best = Math.max(best, cur);
            }
            answers[q] = best;
        }
        return answers;
    }
}
