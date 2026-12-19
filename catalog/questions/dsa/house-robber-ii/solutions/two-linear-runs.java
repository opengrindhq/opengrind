class Solution {
    public int rob(int[] nums) {
        int n = nums.length;
        if (n == 1) {
            return nums[0];
        }
        int best = 0;
        // The first and last houses touch, so every allowed choice leaves out one of them.
        // Run the straight row twice: on houses 1..n-1 (first left out), then on 0..n-2 (last left out).
        int[][] runs = {{1, n}, {0, n - 1}};
        for (int[] run : runs) {
            int start = run[0];
            int end = run[1];
            // take: the best total of this run if house i is taken; skip: if it is not.
            int take = 0;
            int skip = 0;
            for (int i = start; i < end; i++) {
                int money = nums[i];
                int nextTake = skip + money;
                skip = Math.max(skip, take);
                take = nextTake;
            }
            best = Math.max(best, Math.max(take, skip));
        }
        return best;
    }
}
