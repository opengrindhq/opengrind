#include <algorithm>
using namespace std;

class Solution {
public:
    int uniquePaths(int m, int n) {
        // Every route makes total moves, k of them along the shorter side: count the ways to place those k.
        long long total = m + n - 2;
        long long k = min(m, n) - 1;
        long long ways = 1;
        for (long long i = 1; i <= k; i++) {
            long long factor = total - k + i;
            // ways is a route count again after each pass, so the division is exact.
            ways = ways * factor / i;
        }
        return (int)ways;
    }
};
