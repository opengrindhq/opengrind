class Solution {
    public long findKthSmallest(int[] coins, int k) {
        // One term for each group of coins: its least common multiple, and whether it is added or taken away.
        List<long[]> terms = new ArrayList<>();
        for (int coin : coins) {
            int known = terms.size();
            terms.add(new long[]{coin, 1});
            for (int i = 0; i < known; i++) {
                long lcm = terms.get(i)[0], sign = terms.get(i)[1];
                terms.add(new long[]{lcm / gcd(lcm, coin) * coin, -sign});  // one coin more flips the sign
            }
        }

        // The smallest coin alone makes k amounts by high. A larger multiple never fits.
        int smallest = coins[0];
        for (int coin : coins) smallest = Math.min(smallest, coin);
        long low = 1, high = (long) smallest * k;
        List<long[]> live = new ArrayList<>();
        for (long[] term : terms)
            if (term[0] <= high) live.add(term);

        while (low < high) {
            long mid = low + (high - low) / 2;
            long reached = count(live, mid);
            if (reached >= k) high = mid;
            else low = mid + 1;
        }
        return low;
    }

    private long count(List<long[]> live, long limit) {
        long total = 0;
        for (long[] term : live) total += term[1] * (limit / term[0]);
        return total;
    }

    private static long gcd(long a, long b) {
        return b == 0 ? a : gcd(b, a % b);
    }
}
