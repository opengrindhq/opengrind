class Solution {
    public long maxProfit(int[] arr, int m) {
        long hi = 0;
        for (int a : arr) hi = Math.max(hi, a);
        long lo = 1;
        while (lo < hi) {
            long mid = (lo + hi + 1) / 2;
            long count = 0;
            for (int a : arr) if (a >= mid) count += a - mid + 1;
            if (count >= m) lo = mid; else hi = mid - 1;
        }
        long t = lo, total = 0, taken = 0;
        for (int a : arr) {
            if (a > t) {
                long s = t + 1 + a, d = a - t;
                total += (s % 2 == 0) ? (s / 2) * d : s * (d / 2);
                taken += d;
            }
        }
        return total + (m - taken) * t;
    }
}
