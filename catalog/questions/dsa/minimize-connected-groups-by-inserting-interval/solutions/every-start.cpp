#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minGroups(vector<vector<int>>& intervals, int k) {
        vector<vector<int>> ordered = intervals;
        sort(ordered.begin(), ordered.end());
        vector<vector<int>> merged;
        for (const auto& iv : ordered) {
            int lo = iv[0], hi = iv[1];
            if (!merged.empty() && lo <= merged.back()[1]) {
                merged.back()[1] = max(merged.back()[1], hi);
            } else {
                merged.push_back({lo, hi});
            }
        }
        int groups = (int)merged.size();
        int best = 1;
        // Try every first group, and extend the run as far as k allows.
        for (int i = 0; i < groups; i++) {
            int reach = merged[i][1] + k;  // at most 2 * 10^9, so it fits in an int
            for (int j = i; j < groups; j++) {
                if (merged[j][0] > reach) {
                    break;
                }
                int size = j - i + 1;
                best = max(best, size);
            }
        }
        return groups - best + 1;
    }
};
