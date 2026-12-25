#include <vector>
using namespace std;

class Solution {
public:
    bool checkStraightLine(vector<vector<int>>& coordinates) {
        int x0 = coordinates[0][0], y0 = coordinates[0][1];
        int dx = coordinates[1][0] - x0, dy = coordinates[1][1] - y0;
        for (size_t i = 2; i < coordinates.size(); i++) {
            int x = coordinates[i][0], y = coordinates[i][1];
            int across = x - x0, up = y - y0;
            // Repeat this point's step dx times and the first step across times.
            // Both walks then go equally far across, so on one line they end equally high.
            int height = dx * up;
            int needed = dy * across;
            if (height != needed) {
                return false;
            }
        }
        return true;
    }
};
