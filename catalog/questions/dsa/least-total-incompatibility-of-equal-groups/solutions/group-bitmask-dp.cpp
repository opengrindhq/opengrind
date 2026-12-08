#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumIncompatibility(vector<int>& nums, int k) {
        int n = nums.size();
        int m = n / k;
        int full = (1 << n) - 1;
        const int INF = 1000000000;
        // groups[low]: every group of m positions with no repeated value, filed under its first position.
        vector<vector<pair<int, int>>> groups(n);
        for (int mask = 1; mask <= full; mask++) {
            if (__builtin_popcount(mask) != m) continue;
            int lo = INF, hi = -INF;
            bool repeat = false;
            for (int i = 0; i < n; i++) {
                if (!(mask >> i & 1)) continue;
                for (int j = 0; j < i; j++)
                    if ((mask >> j & 1) && nums[j] == nums[i]) repeat = true;
                lo = min(lo, nums[i]);
                hi = max(hi, nums[i]);
            }
            if (!repeat) groups[__builtin_ctz(mask)].push_back({mask, hi - lo});
        }
        vector<int> best(full + 1, INF);
        best[0] = 0;
        for (int used = 0; used < full; used++) {
            if (best[used] >= INF) continue;
            int low = __builtin_ctz(~used);
            for (const auto& g : groups[low]) {
                if (g.first & used) continue;
                best[used | g.first] = min(best[used | g.first], best[used] + g.second);
            }
        }
        return best[full] >= INF ? -1 : best[full];
    }
};
