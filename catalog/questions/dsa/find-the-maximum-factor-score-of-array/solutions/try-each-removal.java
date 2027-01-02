class Solution {
    public long maxScore(int[] nums) {
        int n = nums.length;
        long best = 0;
        for (int skip = -1; skip < n; skip++) {  // -1 drops nothing
            long g = 0, l = 1;
            for (int i = 0; i < n; i++) {
                if (i == skip) continue;
                long x = nums[i];
                g = gcd(g, x);
                l = l / gcd(l, x) * x;
            }
            long score = g * l;
            best = Math.max(best, score);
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
}
