#include <cstdlib>
#include <map>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    double minAreaFreeRect(vector<vector<int>>& points) {
        // Each pair of points is a candidate diagonal, grouped by its midpoint sum and squared length.
        map<tuple<long long, long long, long long>, vector<pair<long long, long long>>> groups;
        double best = -1;
        int n = points.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                long long x1 = points[i][0], y1 = points[i][1];
                long long x2 = points[j][0], y2 = points[j][1];
                auto key = make_tuple(x1 + x2, y1 + y2, (x1 - x2) * (x1 - x2) + (y1 - y2) * (y1 - y2));
                for (auto [dx, dy] : groups[key]) {
                    double area = llabs((x2 - x1) * dy - (y2 - y1) * dx) / 2.0;
                    if (best < 0 || area < best) best = area;
                }
                groups[key].push_back({x2 - x1, y2 - y1});
            }
        }
        return best < 0 ? 0.0 : best;
    }
};
