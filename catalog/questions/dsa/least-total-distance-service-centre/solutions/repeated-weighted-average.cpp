#include <algorithm>
#include <cmath>
#include <vector>
using namespace std;

class Solution {
    double totalAt(const vector<vector<int>>& positions, double x, double y) {
        double sum = 0;
        for (auto& p : positions) sum += std::hypot(p[0] - x, p[1] - y);
        return sum;
    }

public:
    double getMinDistSum(vector<vector<int>>& positions) {
        double x = 0, y = 0;
        for (auto& p : positions) {
            x += p[0];
            y += p[1];
        }
        x /= positions.size();
        y /= positions.size();
        for (int round = 0; round < 5000; round++) {
            double wx = 0, wy = 0, total = 0;
            for (auto& p : positions) {
                double d = std::hypot(p[0] - x, p[1] - y);
                if (d < 1e-12) continue;
                wx += p[0] / d;
                wy += p[1] / d;
                total += 1 / d;
            }
            if (total == 0) break;
            double nx = wx / total, ny = wy / total;
            double moved = std::fabs(nx - x) + std::fabs(ny - y);
            x = nx;
            y = ny;
            if (moved < 1e-11) break;
        }
        // The rounds can leave a customer's own spot, so try those spots too.
        double best = totalAt(positions, x, y);
        for (auto& p : positions) best = min(best, totalAt(positions, p[0], p[1]));
        return best;
    }
};
