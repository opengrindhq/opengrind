#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxSubarrays(int n, vector<vector<int>>& conflictingPairs) {
        int p = conflictingPairs.size();
        long long best = 0;
        for (int skip = 0; skip < p; skip++) {
            // With end r, the starts 1 to blocked[r] are blocked.
            vector<int> blocked(n + 1, 0);
            for (int idx = 0; idx < p; idx++) {
                if (idx == skip) continue;
                int a = conflictingPairs[idx][0], b = conflictingPairs[idx][1];
                blocked[max(a, b)] = max(blocked[max(a, b)], min(a, b));
            }
            long long total = 0;
            for (int r = 1; r <= n; r++) {
                // A pair complete at an earlier end is still complete at this one.
                blocked[r] = max(blocked[r], blocked[r - 1]);
                total += r - blocked[r];
            }
            best = max(best, total);
        }
        return best;
    }
};
