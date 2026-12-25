#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumDivThree(vector<int>& nums) {
        const int neg = -1;
        // best[r]: the largest sum so far that leaves remainder r (neg if there is none yet).
        vector<int> best = {0, neg, neg};
        for (int x : nums) {
            // Read from a copy, so x is added at most once.
            vector<int> before = best;
            for (int r = 0; r < 3; r++) {
                if (before[r] == neg) continue;
                int total = before[r] + x;
                int t = (r + x) % 3;
                int held = best[t];
                best[t] = max(held, total);
            }
        }
        return best[0];
    }
};
