#include <algorithm>
using namespace std;

class Solution {
public:
    int countSetBits(int n) {
        long long total = 0;
        long long big = (long long)n + 1;
        for (int b = 0; (1LL << b) <= n; b++) {
            long long p = 1LL << b;
            long long period = p * 2;
            total += (big / period) * p + max(0LL, big % period - p);
        }
        return (int)(total % 1000000007LL);
    }
};
