#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int largestRectangleArea(vector<int>& heights) {
        int n = heights.size();
        int best = 0;
        for (int start = 0; start < n; start++) {
            int shortest = heights[start];
            for (int end = start; end < n; end++) {
                shortest = min(shortest, heights[end]);
                int width = end - start + 1;
                int area = shortest * width;
                best = max(best, area);
            }
        }
        return best;
    }
};
