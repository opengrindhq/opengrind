class Solution {
    public int minCost(int[] nums, int k) {
        int n = nums.length;
        long[] best = new long[n + 1];
        Arrays.fill(best, Long.MAX_VALUE / 4);
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            int[] counts = new int[n];
            long repeated = 0;
            for (int end = start; end < n; end++) {
                int v = nums[end];
                counts[v]++;
                if (counts[v] == 2) {
                    repeated += 2;
                } else if (counts[v] > 2) {
                    repeated += 1;
                }
                long cost = best[start] + k + repeated;
                long soFar = best[end + 1];
                if (cost < soFar) best[end + 1] = cost;
            }
        }
        return (int) best[n];
    }
}
