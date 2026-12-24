#include <algorithm>
using namespace std;

class Solution {
public:
    int countSetBits(int n) {
        long long total = 0;
        long long rows = (long long)n + 1;  // the numbers 0 to n; 0 adds no ones
        for (int b = 0; (1LL << b) <= n; b++) {
            long long p = 1LL << b;
            long long period = p * 2;  // p zeros, then p ones
            long long whole = rows / period;
            long long leftover = rows % period;
            long long extra = max(0LL, leftover - p);  // the leftover rows start with p zeros
            long long ones = whole * p + extra;
            total += ones;
        }
        return (int)(total % 1000000007LL);
    }
};
