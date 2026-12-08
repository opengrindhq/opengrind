class Solution {
    public int maximumXorProduct(long a, long b, int n) {
        long mask = 0;
        // Bits at or above n can't change, so they already set how far apart the two results start.
        long gap = ((a >> n) << n) - ((b >> n) << n);
        for (int i = n - 1; i >= 0; i--) {
            long bitA = (a >> i) & 1L;
            long bitB = (b >> i) & 1L;
            if (bitA == bitB) {
                mask |= (1L - bitA) << i;
            } else if (gap > 0) {
                mask |= (1L - bitB) << i;
                gap -= 1L << i;
            } else {
                mask |= (1L - bitA) << i;
                gap += 1L << i;
            }
        }
        long mod = 1000000007L;
        long first = (a ^ mask) % mod;
        long second = (b ^ mask) % mod;
        return (int) (first * second % mod);
    }
}
