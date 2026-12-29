#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxSubarrays(int n, vector<vector<int>>& conflictingPairs) {
        int p = conflictingPairs.size();
        // A pair becomes active at its larger number and blocks every start up to its smaller number.
        vector<vector<pair<int, int>>> byRight(n + 1);
        for (int i = 0; i < p; i++) {
            int a = conflictingPairs[i][0], b = conflictingPairs[i][1];
            byRight[max(a, b)].push_back({min(a, b), i});
        }
        int top = 0, second = 0, owner = -1;
        long long base = 0;
        vector<long long> gain(p, 0);
        for (int r = 1; r <= n; r++) {
            for (const auto& item : byRight[r]) {
                int low = item.first, idx = item.second;
                if (low > top) {
                    second = top;
                    top = low;
                    owner = idx;
                } else if (low > second) {
                    second = low;
                }
            }
            // Starts 1 to top are blocked for this end, so r - top starts are open.
            int openStarts = r - top;
            base += openStarts;
            // Starts second + 1 to top are blocked by the owner alone, so dropping it opens them.
            int freed = top - second;
            if (owner >= 0) gain[owner] += freed;
        }
        return base + *max_element(gain.begin(), gain.end());
    }
};
