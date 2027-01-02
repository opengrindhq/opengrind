#include <vector>
#include <algorithm>
#include <climits>
using namespace std;

class Solution {
public:
    int findMinimumTime(vector<int>& strength, int k) {
        int n = strength.size();
        // best[mask]: the least minutes that break exactly the locks in mask.
        vector<int> best(1 << n, INT_MAX);
        best[0] = 0;
        for (int mask = 0; mask < (1 << n); mask++) {
            if (best[mask] == INT_MAX) continue;
            int broken = __builtin_popcount(mask);
            int factor = 1 + broken * k;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) continue;
                int nxt = mask | 1 << i;
                int minutes = (strength[i] + factor - 1) / factor;  // rounded up
                int cost = best[mask] + minutes;
                best[nxt] = min(best[nxt], cost);
            }
        }
        return best[(1 << n) - 1];
    }
};
