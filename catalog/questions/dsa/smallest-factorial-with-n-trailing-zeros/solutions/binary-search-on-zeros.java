class Solution {
    public int smallestFactorial(int n) {
        long lo = 1, hi = 5L * n + 5;
        while (lo < hi) {
            long mid = (lo + hi) / 2, zeros = 0;
            for (long p = 5; p <= mid; p *= 5) zeros += mid / p;
            if (zeros >= n) hi = mid; else lo = mid + 1;
        }
        return (int) lo;
    }
}
