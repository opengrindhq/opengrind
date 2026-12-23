#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int largestRectangleArea(vector<int>& heights) {
        int n = heights.size();
        int best = 0;
        vector<pair<int, int>> stack;  // (start, height) of rectangles still open; heights rise from bottom to top
        for (int i = 0; i <= n; i++) {
            int h = (i == n) ? 0 : heights[i];  // the extra zero-height bar empties the stack
            int start = i;
            while (!stack.empty() && stack.back().second >= h) {
                start = stack.back().first;
                int height = stack.back().second;
                stack.pop_back();
                int width = i - start;
                int area = height * width;
                best = max(best, area);
            }
            stack.push_back({start, h});  // h fits as far back as the last rectangle it closed
        }
        return best;
    }
};
