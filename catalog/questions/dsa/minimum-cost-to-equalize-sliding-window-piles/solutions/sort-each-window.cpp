#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minCostWindows(vector<int>& heights, int k) {
        vector<int> result;
        int n = heights.size();
        int middle = (k - 1) / 2;
        for (int start = 0; start + k <= n; start++) {
            vector<int> window(heights.begin() + start, heights.begin() + start + k);
            sort(window.begin(), window.end());
            int level = window[middle];
            int cost = 0;
            for (int height : window) {
                cost += abs(height - level);
            }
            result.push_back(cost);
        }
        return result;
    }
};
