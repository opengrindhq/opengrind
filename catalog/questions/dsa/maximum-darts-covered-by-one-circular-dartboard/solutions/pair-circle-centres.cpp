#include <algorithm>
#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    int numPoints(vector<vector<int>>& darts, int r) {
        int n = darts.size();
        int best = 1;
        long long r2 = (long long)r * r;
        for (int i = 0; i < n; i++) {
            long long xi = darts[i][0], yi = darts[i][1];
            for (int j = i + 1; j < n; j++) {
                long long xj = darts[j][0], yj = darts[j][1];
                long long dx = xj - xi, dy = yj - yi;
                long long d2 = dx * dx + dy * dy;
                if (d2 > 4 * r2) continue;
                double h = sqrt((double)r2 - d2 / 4.0);
                double d = sqrt((double)d2);
                double mx = (xi + xj) / 2.0, my = (yi + yj) / 2.0;
                double ox = -dy / d * h, oy = dx / d * h;
                double centres[2][2] = {{mx + ox, my + oy}, {mx - ox, my - oy}};
                for (auto &c : centres) {
                    int count = 0;
                    for (auto &p : darts) {
                        double ex = p[0] - c[0], ey = p[1] - c[1];
                        if (ex * ex + ey * ey <= (double)r2 + 1e-6) count++;
                    }
                    best = max(best, count);
                }
            }
        }
        return best;
    }
};
