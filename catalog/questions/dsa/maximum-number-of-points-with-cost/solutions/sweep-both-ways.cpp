#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxPoints(vector<vector<int>>& points) {
        int n = points[0].size();
        vector<long long> best(points[0].begin(), points[0].end());
        for (size_t r = 1; r < points.size(); r++) {
            // fromLeft[c]: best score carried into column c from the left, paying one per column.
            vector<long long> fromLeft(n), fromRight(n);
            fromLeft[0] = best[0];
            for (int c = 1; c < n; c++) fromLeft[c] = max(best[c], fromLeft[c - 1] - 1);
            fromRight[n - 1] = best[n - 1];
            for (int c = n - 2; c >= 0; c--) fromRight[c] = max(best[c], fromRight[c + 1] - 1);
            vector<long long> next(n);
            for (int c = 0; c < n; c++) next[c] = points[r][c] + max(fromLeft[c], fromRight[c]);
            best = next;
        }
        return *max_element(best.begin(), best.end());
    }
};
