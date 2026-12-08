#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int largestRectangleArea(vector<int>& heights) {
        int n = heights.size();
        int best = 0;
        vector<pair<int, int>> stack;  // (start index, height)
        for (int i = 0; i <= n; i++) {
            int h = (i == n) ? 0 : heights[i];
            int start = i;
            while (!stack.empty() && stack.back().second >= h) {
                auto [s, top] = stack.back();
                stack.pop_back();
                best = max(best, top * (i - s));
                start = s;
            }
            stack.push_back({start, h});
        }
        return best;
    }
};
