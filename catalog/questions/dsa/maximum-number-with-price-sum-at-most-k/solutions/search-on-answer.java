class Solution {
    public long findMaximumNumber(long k, int x) {
        long low = 0, high = 1L << 53;
        while (low < high) {
            long mid = low + (high - low + 1) / 2;
            if (totalPrice(mid, k, x) <= k) {
                low = mid;
            } else {
                high = mid - 1;
            }
        }
        return low;
    }

    public long totalPrice(long num, long k, int x) {
        long total = 0;
        for (int position = x; (1L << (position - 1)) <= num; position += x) {
            long half = 1L << (position - 1);
            long full = (num + 1) / (2 * half);
            long rest = (num + 1) % (2 * half);
            total += full * half + Math.max(0, rest - half);
            if (total > k) {
                return total;
            }
        }
        return total;
    }
}
