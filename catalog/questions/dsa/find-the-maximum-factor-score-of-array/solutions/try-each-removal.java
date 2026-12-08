class Solution {
    public long maxScore(int[] nums) {
        long best = factorScore(nums, -1);
        for (int i = 0; i < nums.length; i++) {
            best = Math.max(best, factorScore(nums, i));
        }
        return best;
    }

    // The factor score of the numbers, leaving out the one at index skip (-1 leaves out none).
    private long factorScore(int[] nums, int skip) {
        long g = 0, l = 1;
        for (int i = 0; i < nums.length; i++) {
            if (i == skip) continue;
            long x = nums[i];
            g = gcd(g, x);
            l = l / gcd(l, x) * x;
        }
        return g * l;
    }

    private long gcd(long a, long b) {
        while (b != 0) {
            long t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
