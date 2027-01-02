class Solution {
    public long maxScore(int[] nums) {
        int n = nums.length;
        long[] beforeGcd = new long[n];
        long[] beforeLcm = new long[n];
        long allGcd = 0, allLcm = 1;
        for (int i = 0; i < n; i++) {
            // Store the pair for the numbers before nums[i], then take nums[i] in.
            beforeGcd[i] = allGcd;
            beforeLcm[i] = allLcm;
            allGcd = gcd(allGcd, nums[i]);
            allLcm = lcm(allLcm, nums[i]);
        }
        long best = allGcd * allLcm;  // nothing dropped

        long afterGcd = 0, afterLcm = 1;
        for (int i = n - 1; i >= 0; i--) {
            // Drop nums[i]: join the numbers before it with the numbers after it.
            long g = gcd(beforeGcd[i], afterGcd);
            long l = lcm(beforeLcm[i], afterLcm);
            long score = g * l;
            best = Math.max(best, score);
            afterGcd = gcd(afterGcd, nums[i]);
            afterLcm = lcm(afterLcm, nums[i]);
        }
        return best;
    }

    private long gcd(long a, long b) {
        while (b != 0) {
            long t = a % b;
            a = b;
            b = t;
        }
        return a;
    }

    private long lcm(long a, long b) {
        return a / gcd(a, b) * b;
    }
}
