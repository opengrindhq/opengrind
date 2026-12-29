#include <vector>
using namespace std;

class Solution {
public:
    vector<int> filterRestaurants(vector<vector<int>>& restaurants, int veganFriendly, int maxPrice, int maxDistance) {
        vector<vector<int>> kept;
        for (const auto& r : restaurants) {
            bool veganOk = veganFriendly == 0 || r[2] == 1;
            if (veganOk && r[3] <= maxPrice && r[4] <= maxDistance) kept.push_back(r);
        }

        vector<int> ids;
        vector<bool> taken(kept.size(), false);
        while (ids.size() < kept.size()) {
            int best = -1;
            for (int i = 0; i < (int)kept.size(); i++) {
                if (taken[i]) continue;
                if (best == -1 || kept[i][1] > kept[best][1] ||
                    (kept[i][1] == kept[best][1] && kept[i][0] > kept[best][0])) best = i;
            }
            taken[best] = true;
            const auto& pick = kept[best];
            ids.push_back(pick[0]);
        }
        return ids;
    }
};
