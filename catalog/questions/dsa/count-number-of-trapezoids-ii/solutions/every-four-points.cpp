#include <array>
#include <vector>
using namespace std;

class Solution {
public:
    long long countTrapezoids(vector<vector<int>>& points) {
        // True when segment p-q is parallel to segment r-s and on a different line.
        auto sidesMatch = [&](const array<int, 4>& split) {
            auto [p, q, r, s] = split;
            long long px = points[p][0], py = points[p][1];
            long long qx = points[q][0], qy = points[q][1];
            long long rx = points[r][0], ry = points[r][1];
            long long sx = points[s][0], sy = points[s][1];
            bool sameWay = (qx - px) * (sy - ry) == (qy - py) * (sx - rx);
            return sameWay && (qx - px) * (ry - py) != (qy - py) * (rx - px);
        };
        int n = points.size();
        long long total = 0;
        for (int i = 0; i < n - 3; i++) {
            for (int j = i + 1; j < n - 2; j++) {
                for (int k = j + 1; k < n - 1; k++) {
                    for (int m = k + 1; m < n; m++) {
                        // Four points split into two pairs in three ways.
                        array<array<int, 4>, 3> splits = {{{i, j, k, m}, {i, k, j, m}, {i, m, j, k}}};
                        int parallel = 0;
                        for (auto& split : splits) {
                            if (sidesMatch(split)) parallel++;
                        }
                        // One parallel split or two, it is still one shape.
                        if (parallel > 0) total++;
                    }
                }
            }
        }
        return total;
    }
};
