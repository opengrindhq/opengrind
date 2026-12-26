#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumLines(vector<vector<int>>& stockPrices) {
        vector<vector<int>> points = stockPrices;
        sort(points.begin(), points.end());
        if (points.size() <= 1) return 0;
        int lines = 1;
        for (size_t i = 2; i < points.size(); i++) {
            long long x0 = points[i - 2][0], y0 = points[i - 2][1];
            long long x1 = points[i - 1][0], y1 = points[i - 1][1];
            long long x2 = points[i][0], y2 = points[i][1];
            long long riseBefore = y1 - y0, runBefore = x1 - x0;
            long long riseNow = y2 - y1, runNow = x2 - x1;
            // Repeat each step until both cover the same days. They share a line only if they rise equally there.
            long long heightBefore = riseBefore * runNow;
            long long heightNow = riseNow * runBefore;
            if (heightBefore != heightNow) lines++;
        }
        return lines;
    }
};
