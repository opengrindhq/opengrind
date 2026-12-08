class Solution {
    public long findKthSmallest(int[] coins, int k) {
        // Each subset of coins gives its lowest common multiple, signed by inclusion-exclusion.
        List<long[]> terms = new ArrayList<>();
        for (int coin : coins) {
            int n = terms.size();
            terms.add(new long[]{coin, 1});
            for (int i = 0; i < n; i++) {
                long[] t = terms.get(i);
                terms.add(new long[]{t[0] / gcd(t[0], coin) * coin, -t[1]});
            }
        }
        int minCoin = coins[0];
        for (int coin : coins) minCoin = Math.min(minCoin, coin);
        long high = (long) minCoin * k;
        List<long[]> live = new ArrayList<>();
        for (long[] term : terms)
            if (term[0] <= high) live.add(term);
        long low = 1;
        while (low < high) {
            long mid = low + (high - low) / 2;
            if (count(live, mid) >= k) high = mid;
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
