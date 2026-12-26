class Solution {
    private static final long MOD = 1000000007L;

    public int[] repeatedRangeSums(int[] nums, int[][] queries) {
        int n = nums.length;
        // prefix[k] is the sum of the first k values of nums.
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) {
            prefix[i + 1] = prefix[i] + nums[i];
        }
        long copySum = prefix[n];
        int[] answers = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int l = queries[q][0], r = queries[q][1];
            long upToR = upto(prefix, n, copySum, r);
            long beforeL = upto(prefix, n, copySum, l - 1);
            long answer = (upToR - beforeL) % MOD;
            if (answer < 0) answer += MOD;
            answers[q] = (int) answer;
        }
        return answers;
    }

    // The sum of positions 1 to x, reduced.
    private long upto(long[] prefix, int n, long copySum, int x) {
        long copies = x / n;
        int rem = x % n;
        long leftover = prefix[rem];
        long total = (copies % MOD) * (copySum % MOD) + leftover;
        return total % MOD;
    }
}
