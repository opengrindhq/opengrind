#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minGroups(vector<vector<int>>& intervals, int k) {
        vector<vector<int>> items = intervals;
        sort(items.begin(), items.end());
        vector<vector<int>> merged;
        for (const auto& iv : items) {
            if (!merged.empty() && iv[0] <= merged.back()[1]) {
                merged.back()[1] = max(merged.back()[1], iv[1]);
            } else {
                merged.push_back({iv[0], iv[1]});
            }
        }
        int groups = (int)merged.size();
        int best = 1;
        int j = 0;
        for (int i = 0; i < groups; i++) {
            j = max(j, i);
            while (j + 1 < groups && merged[j + 1][0] - merged[i][1] <= k) {
                j++;
            }
            best = max(best, j - i + 1);
        }
        return groups - best + 1;
    }
};
