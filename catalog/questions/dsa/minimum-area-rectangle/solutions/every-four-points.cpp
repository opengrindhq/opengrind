#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minAreaRect(vector<vector<int>>& points) {
        int n = points.size();
        long long best = -1;
        for (int a = 0; a < n - 3; a++) {
            for (int b = a + 1; b < n - 2; b++) {
                for (int c = b + 1; c < n - 1; c++) {
                    for (int d = c + 1; d < n; d++) {
                        int xs[4] = {points[a][0], points[b][0], points[c][0], points[d][0]};
                        int ys[4] = {points[a][1], points[b][1], points[c][1], points[d][1]};
                        sort(xs, xs + 4);
                        sort(ys, ys + 4);
                        int width = xs[2] - xs[0], height = ys[2] - ys[0];
                        // Two x values, each used by two corners, and two y values, each used by two corners.
                        bool pairsUp = xs[0] == xs[1] && xs[2] == xs[3] && ys[0] == ys[1] && ys[2] == ys[3];
                        long long area = (long long)width * height;
                        if (pairsUp && area > 0 && (best < 0 || area < best)) best = area;
                    }
                }
            }
        }
        return best < 0 ? 0 : (int)best;
    }
};
