#include <cstdlib>
#include <map>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    double minAreaFreeRect(vector<vector<int>>& points) {
        // Each pair of points is a possible diagonal, stored under its coordinate sums and squared length.
        map<tuple<long long, long long, long long>, vector<pair<long long, long long>>> groups;
        double best = -1;
        int n = points.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                auto &p = points[i], &q = points[j];
                long long dx = q[0] - p[0], dy = q[1] - p[1];
                long long sumX = p[0] + q[0], sumY = p[1] + q[1];
                long long length2 = dx * dx + dy * dy;
                auto key = make_tuple(sumX, sumY, length2);
                for (auto [ex, ey] : groups[key]) {
                    // Two diagonals in one group form a rectangle; its area is half their cross product.
                    double area = llabs(dx * ey - dy * ex) / 2.0;
                    if (best < 0 || area < best) best = area;
                }
                groups[key].push_back({dx, dy});
            }
        }
        return best < 0 ? 0.0 : best;
    }
};
