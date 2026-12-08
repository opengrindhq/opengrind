#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSideJumps(vector<int>& obstacles) {
        int inf = (int)obstacles.size() + 1;
        vector<int> jumps = {1, 0, 1};
        for (size_t i = 1; i < obstacles.size(); i++) {
            int blocked = obstacles[i] - 1;
            if (blocked >= 0) jumps[blocked] = inf;
            int best = min({jumps[0], jumps[1], jumps[2]});
            for (int lane = 0; lane < 3; lane++) {
                if (lane != blocked) jumps[lane] = min(jumps[lane], best + 1);
            }
        }
        return min({jumps[0], jumps[1], jumps[2]});
    }
};
