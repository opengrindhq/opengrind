#include <algorithm>
using namespace std;

class Solution {
public:
    int nthMagicalNumber(int n, int a, int b) {
        const long long MOD = 1000000007LL;
        long long both = (long long)a / gcdOf(a, b) * b;
        long long lo = 1, hi = (long long)n * min(a, b);
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            long long count = mid / a + mid / b - mid / both;
            if (count >= n) {
                hi = mid;
            } else {
                lo = mid + 1;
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
