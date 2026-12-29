#include <algorithm>
#include <climits>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maxBuilding(int n, vector<vector<int>>& restrictions) {
        // Building 1 is fixed at height 0, so it joins the limits as well.
        vector<vector<int>> limits = {{1, 0}};
        for (auto& r : restrictions) limits.push_back(r);
        long long best = 0;
        for (int i = 1; i <= n; i++) {
            // Walking away from a limited building, the row can climb by at most 1 at each step.
            long long height = LLONG_MAX;
            for (auto& pair : limits) {
                int building = pair[0], limit = pair[1];
                long long allowed = (long long)limit + abs(i - building);
                height = min(height, allowed);
            }
            best = max(best, height);
        }
        return (int)best;
    }
};
