#include <algorithm>
#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    double largestTriangleArea(vector<vector<int>>& points) {
        double best = 0.0;
        int n = points.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    long long cross = (long long)(points[j][0] - points[i][0]) * (points[k][1] - points[i][1]) -
                                      (long long)(points[k][0] - points[i][0]) * (points[j][1] - points[i][1]);
                    best = max(best, fabs((double)cross) / 2.0);
                }
            }
        }
        return best;
    }
};
