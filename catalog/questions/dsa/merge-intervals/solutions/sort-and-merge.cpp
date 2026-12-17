#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> merge(vector<vector<int>>& intervals) {
        vector<vector<int>> ordered = intervals;
        sort(ordered.begin(), ordered.end());
        vector<vector<int>> merged;
        for (const auto& interval : ordered) {
            int start = interval[0], end = interval[1];
            if (!merged.empty() && start <= merged.back()[1]) {
                merged.back()[1] = max(merged.back()[1], end);
            } else {
                merged.push_back({start, end});
            }
        }
        return merged;
    }
};
