#include <algorithm>
using namespace std;

class Solution {
public:
    int nthUglyNumber(int n, int a, int b, int c) {
        long long ab = lcm(a, b), ac = lcm(a, c), bc = lcm(b, c), abc = lcm(ab, c);
        // The first n multiples of the smallest number are all ugly, so the answer is never above the nth.
        long long lo = 1, hi = n * (long long)min({a, b, c});
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            long long singles = mid / a + mid / b + mid / c;
            long long pairs = mid / ab + mid / ac + mid / bc;
            long long triple = mid / abc;
            long long count = singles - pairs + triple;  // each ugly number up to mid, exactly once
            if (count >= n) {
                hi = mid;  // enough: the answer is mid or below
            } else {
                lo = mid + 1;  // too few: the answer is above mid
            }
        }
        return (int)lo;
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

    static long long lcm(long long x, long long y) {
        return x / gcdOf(x, y) * y;
    }
};
