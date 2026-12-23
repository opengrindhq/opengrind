#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> kClosest(vector<vector<int>>& points, int k) {
        vector<vector<int>> keep;
        int n = points.size();
        for (int i = 0; i < n; i++) {
            int xi = points[i][0], yi = points[i][1];
            int di = xi * xi + yi * yi;
            int nearer = 0;
            for (int j = 0; j < n; j++) {
                int xj = points[j][0], yj = points[j][1];
                int dj = xj * xj + yj * yj;
                // A tie counts as nearer only when the other point comes earlier in the list.
                if (dj < di || (dj == di && j < i)) {
                    nearer++;
                }
            }
            if (nearer < k) {
                keep.push_back({xi, yi});
            }
        }
        return keep;
    }
};
