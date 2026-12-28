class Solution {
    long long trailingZeros(long long m) {
        long long count = 0;
        long long power = 5;
        while (power <= m) {
            count += m / power;  // the numbers up to m that hold one more 5
            power *= 5;
        }
        return count;
    }

public:
    int smallestFactorial(int n) {
        long long lo = 1, hi = 5LL * n + 5;
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            long long zeros = trailingZeros(mid);
            if (zeros >= n) {
                hi = mid;  // enough: mid may be the answer, anything larger is not
            } else {
                lo = mid + 1;  // too few: mid and everything smaller are out
            }
        }
        return (int)lo;
    }
};
