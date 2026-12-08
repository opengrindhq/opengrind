#include <algorithm>
using namespace std;

class Solution {
public:
    int findKthNumber(int m, int n, int k) {
        long long lo = 1, hi = (long long)m * n;
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            // Row i holds i, 2i, 3i, ...: min(n, mid / i) of its cells are at most mid.
            long long atMost = 0;
            for (long long i = 1; i <= m; i++) {
                atMost += min<long long>(n, mid / i);
            }
            if (atMost >= k) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return (int)lo;
    }
};
