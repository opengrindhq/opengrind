#include <string>
using namespace std;

class Solution {
    // The sum 1 + base + base^2 + ... with `digits` terms. It stops at limit + 1 once it passes limit.
    long long digitSum(long long base, int digits, long long limit) {
        long long total = 0, power = 1;
        for (int i = 0; i < digits; i++) {
            total += power;
            if (total > limit) return limit + 1;
            if (i + 1 < digits) {
                if (power > limit / base) return limit + 1;
                power *= base;
            }
        }
        return total;
    }

public:
    string smallestGoodBase(string n) {
        long long limit = stoll(n);
        // More ones means a smaller base, so try the largest count first.
        for (int digits = 62; digits >= 2; digits--) {
            long long lo = 2, hi = limit - 1;
            while (lo <= hi) {
                long long mid = lo + (hi - lo) / 2;
                long long total = digitSum(mid, digits, limit);
                if (total == limit) return to_string(mid);
                if (total < limit) lo = mid + 1;
                else hi = mid - 1;
            }
        }
        return to_string(limit - 1);
    }
};
