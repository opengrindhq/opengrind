#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> leftmostBuildingQueries(vector<int>& heights, vector<vector<int>>& queries) {
        int n = heights.size();
        int q = queries.size();
        vector<int> answer(q, -1);
        // waiting[i] holds (query index, bar) for queries whose later building is i and that need a taller building after it.
        vector<vector<pair<int, int>>> waiting(n);
        for (int qi = 0; qi < q; qi++) {
            int a = queries[qi][0], b = queries[qi][1];
            if (a > b) {
                swap(a, b);
            }
            if (a == b || heights[a] < heights[b]) {
                answer[qi] = b;
            } else {
                waiting[b].push_back({qi, heights[a]});
            }
        }
        // Records of the sweep: negated heights increase from bottom to top, with their building indexes alongside.
        vector<int> negHeights, recordIndex;
        for (int i = n - 1; i >= 0; i--) {
            for (auto& item : waiting[i]) {
                int pos = lower_bound(negHeights.begin(), negHeights.end(), -item.second) - negHeights.begin();
                if (pos > 0) {
                    answer[item.first] = recordIndex[pos - 1];
                }
            }
            while (!negHeights.empty() && -negHeights.back() <= heights[i]) {
                negHeights.pop_back();
                recordIndex.pop_back();
            }
            negHeights.push_back(-heights[i]);
            recordIndex.push_back(i);
        }
        return answer;
    }
};
