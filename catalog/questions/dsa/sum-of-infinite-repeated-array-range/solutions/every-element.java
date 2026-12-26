class Solution {
    public int[] repeatedRangeSums(int[] nums, int[][] queries) {
        final long MOD = 1000000007L;
        int n = nums.length;
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int l = queries[q][0], r = queries[q][1];
            long total = 0;
            for (int pos = l; pos <= r; pos++) {
                total += nums[(pos - 1) % n];
            }
            answers[q] = (int) (total % MOD);
        }
        return answers;
    }
}
