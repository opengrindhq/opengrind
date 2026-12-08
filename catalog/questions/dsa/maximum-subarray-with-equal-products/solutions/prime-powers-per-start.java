class Solution {
    public int maxLength(int[] nums) {
        int[] primes = {2, 3, 5, 7};
        int n = nums.length;
        int[][] powers = new int[n][4];
        for (int i = 0; i < n; i++) {
            for (int k = 0; k < 4; k++) {
                int x = nums[i], e = 0;
                while (x % primes[k] == 0) {
                    x /= primes[k];
                    e++;
                }
                powers[i][k] = e;
            }
        }

        int best = 0;
        for (int start = 0; start < n; start++) {
            int[] total = new int[4];
            int[] high = new int[4];
            int[] low = new int[4];
            Arrays.fill(low, 100);
            for (int end = start; end < n; end++) {
                boolean balanced = true;
                for (int k = 0; k < 4; k++) {
                    int e = powers[end][k];
                    total[k] += e;
                    high[k] = Math.max(high[k], e);
                    low[k] = Math.min(low[k], e);
                    if (total[k] != high[k] + low[k]) balanced = false;
                }
                if (balanced) best = Math.max(best, end - start + 1);
            }
        }
        return best;
    }
}
