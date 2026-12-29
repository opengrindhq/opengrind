#include <algorithm>
#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxRectangleArea(vector<int>& x_coord, vector<int>& y_coord) {
        int n = x_coord.size();
        vector<pair<int, int>> points(n);
        for (int k = 0; k < n; k++) points[k] = {x_coord[k], y_coord[k]};
        sort(points.begin(), points.end());
        set<pair<int, int>> present(points.begin(), points.end());
        long long best = -1;
        // Take each point as the bottom left corner, with each point as the top right one.
        for (auto& [left, bottom] : points) {
            for (auto& [right, top] : points) {
                if (left >= right || bottom >= top) continue;
                if (!present.count({left, top}) || !present.count({right, bottom})) continue;
                long long area = (long long)(right - left) * (top - bottom);
                // Points inside or on the edges, besides the four corners.
                int others = -4;
                for (auto& [x, y] : points) {
                    if (left <= x && x <= right && bottom <= y && y <= top) others++;
                }
                if (others == 0) best = max(best, area);
            }
        }
        return best;
    }
};
