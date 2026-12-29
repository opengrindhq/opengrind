class Solution {
    public int minCost(int[] nums, int k) {
        int n = nums.length;
        long best = Long.MAX_VALUE;
        // Bit i of `cuts` says whether to cut after position i, so counting up tries every way to cut.
        for (long cuts = 0; cuts < 1L << (n - 1); cuts++) {
            List<int[]> pieces = new ArrayList<>();
            List<Long> prices = new ArrayList<>();
            int start = 0;
            for (int end = 0; end < n; end++) {
                if (end == n - 1 || ((cuts >> end) & 1) == 1) {
                    int[] piece = Arrays.copyOfRange(nums, start, end + 1);
                    int repeated = 0;
                    for (int v : piece) {
                        int count = 0;
                        for (int other : piece) if (other == v) count++;
                        if (count > 1) repeated++;
                    }
                    pieces.add(piece);
                    prices.add((long) k + repeated);
                    start = end + 1;
                }
            }
            long cost = 0;
            for (long price : prices) cost += price;
            best = Math.min(best, cost);
        }
        return (int) best;
    }
}
