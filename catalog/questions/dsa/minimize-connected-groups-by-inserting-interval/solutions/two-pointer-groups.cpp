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
        int j = 0;
        for (int i = 0; i < groups; i++) {
            // Starting where group i ends, the new interval gets as far as reach.
            int reach = merged[i][1] + k;  // at most 2 * 10^9, so it fits in an int
            j = max(j, i);
            while (j + 1 < groups && merged[j + 1][0] <= reach) {
                j++;
            }
            int size = j - i + 1;
            best = max(best, size);
        }
        // Joining best groups into one removes best - 1 groups.
        return groups - best + 1;
    }
};
