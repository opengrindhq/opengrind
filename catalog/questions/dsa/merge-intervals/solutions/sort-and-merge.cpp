#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> merge(vector<vector<int>>& intervals) {
        vector<vector<int>> sorted_intervals = intervals;
        sort(sorted_intervals.begin(), sorted_intervals.end());
        vector<vector<int>> out;
        for (const auto& cur : sorted_intervals) {
            if (!out.empty() && cur[0] <= out.back()[1]) {
                out.back()[1] = max(out.back()[1], cur[1]);
            } else {
                out.push_back(cur);
            }
        }
        return out;
    }
};
