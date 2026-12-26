#include <algorithm>
using namespace std;

class Solution {
public:
    int nthMagicalNumber(int n, int a, int b) {
        const long long MOD = 1000000007LL;
        long long both = (long long)a / gcdOf(a, b) * b;  // the smallest number both divide
        // The first n multiples of the smaller number are all magical, so the answer is never above the nth.
        long long lo = 1, hi = (long long)n * min(a, b);
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            long long in_a = mid / a, in_b = mid / b, in_both = mid / both;
            long long count = in_a + in_b - in_both;  // each magical number up to mid, exactly once
            if (count >= n) {
                hi = mid;  // enough: the answer is mid or below
            } else {
                lo = mid + 1;  // too few: the answer is above mid
            }
        }
        return (int)(lo % MOD);
    }

private:
    static long long gcdOf(long long x, long long y) {
        while (y != 0) {
            long long t = x % y;
            x = y;
            y = t;
        }
        return x;
    }
};
