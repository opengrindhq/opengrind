#include <vector>
using namespace std;

class Solution {
public:
    int minTowers(vector<int>& arr) {
        // Every tower is kept whole, from its floor cube up to its top.
        vector<vector<int>> towers;
        for (int cube : arr) {
            // best is the tower with the smallest top that is still larger than the cube.
            int best = -1;
            for (int i = 0; i < (int)towers.size(); i++) {
                int top = towers[i].back();
                if (top > cube && (best == -1 || top < towers[best].back())) {
                    best = i;
                }
            }
            if (best == -1) {
                // No top is larger, so the cube starts a new tower.
                best = (int)towers.size();
                towers.push_back({});
            }
            towers[best].push_back(cube);
        }
        return (int)towers.size();
    }
};
