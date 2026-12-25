#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> outerTrees(vector<vector<int>>& trees) {
        vector<vector<int>>& pts = trees;
        if (pts.size() == 1) return pts;

        vector<vector<int>> fence;
        for (auto& p : pts) {
            for (auto& q : pts) {
                if (q == p) continue;
                int dx = q[0] - p[0], dy = q[1] - p[1];
                // Above 0: r is left of the line from p to q. Below 0: right of it. 0: on it.
                vector<int> sides;
                for (auto& r : pts) sides.push_back(dx * (r[1] - p[1]) - dy * (r[0] - p[0]));
                int lowest = *min_element(sides.begin(), sides.end());
                int highest = *max_element(sides.begin(), sides.end());
                // p is on the fence if no two trees are on opposite sides of the line.
                if (lowest >= 0 || highest <= 0) {
                    fence.push_back(p);
                    break;
                }
            }
        }
        return fence;
    }
};
