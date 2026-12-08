#include <vector>
using namespace std;

class Solution {
public:
    bool checkStraightLine(vector<vector<int>>& coordinates) {
        int x0 = coordinates[0][0], y0 = coordinates[0][1];
        int dx = coordinates[1][0] - x0, dy = coordinates[1][1] - y0;
        for (size_t i = 2; i < coordinates.size(); i++) {
            int x = coordinates[i][0], y = coordinates[i][1];
            // The step to this point must match the step to the second point: their cross product is zero.
            if (dx * (y - y0) != dy * (x - x0)) {
                return false;
            }
        }
        return true;
    }
};
