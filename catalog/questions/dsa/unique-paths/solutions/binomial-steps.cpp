#include <algorithm>
using namespace std;

class Solution {
public:
    int uniquePaths(int m, int n) {
        // Every route has the same number of downs and rights, so count the ways to order those moves.
        long long total = m + n - 2;
        long long k = min(m, n) - 1;
        long long ways = 1;
        for (long long i = 1; i <= k; i++) {
            // Each step is a whole number, so the division is exact.
            ways = ways * (total - k + i) / i;
        }
        return (int)ways;
    }
};
