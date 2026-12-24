#include <vector>
using namespace std;

class Solution {
public:
    int findMaxValueOfEquation(vector<vector<int>>& points, int k) {
        int best = 0;
        bool found = false;
        int n = points.size();
        for (int i = 0; i < n; i++) {
            int xi = points[i][0], yi = points[i][1];
            for (int j = i + 1; j < n; j++) {
                int xj = points[j][0], yj = points[j][1];
                int gap = xj - xi;
                if (gap > k) break;  // x only grows, so every later point is too far as well
                int value = yi + yj + gap;
                if (!found || value > best) best = value;
                found = true;
            }
        }
        return best;
    }
};
