#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSideJumps(vector<int>& obstacles) {
        int inf = (int)obstacles.size() + 1; // more than any real answer, so it never wins
        // jumps[lane]: fewest side jumps to stand in lane + 1 at the current point.
        vector<int> jumps = {1, 0, 1};
        for (int point = 1; point < (int)obstacles.size(); point++) {
            int blocked = obstacles[point] - 1; // -1 when the point is clear
            if (blocked >= 0) jumps[blocked] = inf;
            int best = min({jumps[0], jumps[1], jumps[2]});
            for (int lane = 0; lane < 3; lane++) {
                if (lane != blocked && best + 1 < jumps[lane]) jumps[lane] = best + 1;
            }
        }
        int fewest = min({jumps[0], jumps[1], jumps[2]});
        return fewest;
    }
};
