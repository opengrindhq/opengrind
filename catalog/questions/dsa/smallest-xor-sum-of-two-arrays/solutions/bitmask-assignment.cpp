#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int smallestXorSum(vector<int>& nums1, vector<int>& nums2) {
        int n = (int)nums1.size();
        int full = 1 << n;
        // best[mask]: the least XOR sum so far, pairing the nums2 values in mask with the first few nums1 values.
        vector<int> best(full, INT_MAX);
        best[0] = 0;
        for (int mask = 0; mask < full; mask++) {
            if (best[mask] == INT_MAX) continue;
            int i = __builtin_popcount(mask);  // the next nums1 value to pair
            if (i == n) continue;
            for (int j = 0; j < n; j++) {
                if (!((mask >> j) & 1)) {
                    int nxt = mask | (1 << j);
                    int cost = best[mask] + (nums1[i] ^ nums2[j]);
                    if (cost < best[nxt]) best[nxt] = cost;
                }
            }
        }
        return best[full - 1];
    }
};
