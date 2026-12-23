#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findMinArrowShots(vector<vector<int>>& points) {
        vector<vector<int>> remaining = points;
        int arrows = 0;
        while (!remaining.empty()) {
            // Read every balloon left to find the one that ends first.
            vector<int> first = *min_element(remaining.begin(), remaining.end(),
                [](const vector<int>& p, const vector<int>& q) { return p[1] < q[1]; });
            int shot = first[1];
            vector<vector<int>> burst;
            vector<vector<int>> kept;
            for (const vector<int>& balloon : remaining) {
                if (balloon[0] <= shot && shot <= balloon[1]) {
                    burst.push_back(balloon);
                } else {
                    kept.push_back(balloon);
                }
            }
            remaining = kept;
            arrows++;
        }
        return arrows;
    }
};
