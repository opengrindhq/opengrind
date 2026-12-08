class Solution {
    public long minimumCost(int[] nums, int[] cost, int k) {
        int n = nums.length;
        long[] prefix = new long[n + 1];
        long[] total = new long[n + 1];
        for (int j = 0; j < n; j++) {
            prefix[j + 1] = prefix[j] + nums[j];
            total[j + 1] = total[j] + cost[j];
        }
        // best[b]: the cheapest split of the first b numbers into exactly `pieces` pieces, -1 when impossible.
        long[] best = new long[n + 1];
        Arrays.fill(best, -1);
        best[0] = 0;
        long answer = -1;
        // Each earlier cut a is a line with slope -total[a] and height best[a], read at x = prefix[b] + k * pieces.
        // Every value stays below 2 * 10^12, so the 64-bit products in the hull test cannot overflow.
        long[] slope = new long[n + 1];
        long[] height = new long[n + 1];
        for (int pieces = 1; pieces <= n; pieces++) {
            int size = 0;
            int head = 0;
            long[] fresh = new long[n + 1];
            Arrays.fill(fresh, -1);
            for (int b = pieces; b <= n; b++) {
                int a = b - 1;
                if (best[a] >= 0) {
                    long m = -total[a];
                    long q = best[a];
                    while (size - head >= 2) {
                        long m1 = slope[size - 2], q1 = height[size - 2];
                        long m2 = slope[size - 1], q2 = height[size - 1];
                        if ((q - q2) * (m1 - m2) <= (q2 - q1) * (m2 - m)) size--;
                        else break;
                    }
                    slope[size] = m;
                    height[size] = q;
                    size++;
                }
                long x = prefix[b] + (long) k * pieces;
                while (size - head >= 2 && slope[head] * x + height[head] >= slope[head + 1] * x + height[head + 1]) {
                    head++;
                }
                fresh[b] = slope[head] * x + height[head] + x * total[b];
            }
            best = fresh;
            if (best[n] >= 0 && (answer < 0 || best[n] < answer)) answer = best[n];
        }
        return answer;
    }
}
