class Solution {
public:
    int smallestFactorial(int n) {
        long long lo = 1, hi = 5LL * n + 5;
        while (lo < hi) {
            long long mid = (lo + hi) / 2, zeros = 0;
            for (long long p = 5; p <= mid; p *= 5) zeros += mid / p;
            if (zeros >= n) hi = mid; else lo = mid + 1;
        }
        return (int)lo;
    }
};
