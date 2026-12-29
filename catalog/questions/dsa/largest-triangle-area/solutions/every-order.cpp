#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    double largestTriangleArea(vector<vector<int>>& points) {
        double best = 0.0;
        int n = points.size();
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                for (int k = 0; k < n; k++) {
                    if (i == j || i == k || j == k) continue;
                    int dx1 = points[j][0] - points[i][0], dy1 = points[j][1] - points[i][1];
                    int dx2 = points[k][0] - points[i][0], dy2 = points[k][1] - points[i][1];
                    int cross = dx1 * dy2 - dx2 * dy1;
                    double area = abs(cross) / 2.0;
                    best = max(best, area);
                }
            }
        }
        return best;
    }
};
