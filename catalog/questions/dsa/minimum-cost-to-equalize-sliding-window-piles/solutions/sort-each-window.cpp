#include <algorithm>
#include <cstdlib>
#include <numeric>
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
            vector<int> moves;
            for (int height : window) {
                moves.push_back(abs(height - level));
            }
            int cost = accumulate(moves.begin(), moves.end(), 0);
            result.push_back(cost);
        }
        return result;
    }
};
