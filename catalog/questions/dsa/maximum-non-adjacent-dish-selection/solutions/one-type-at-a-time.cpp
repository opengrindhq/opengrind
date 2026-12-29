#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int bestDishType(vector<int>& dishes) {
        vector<int> kinds(dishes);
        sort(kinds.begin(), kinds.end());
        kinds.erase(unique(kinds.begin(), kinds.end()), kinds.end());

        int best = -1, bestPicks = 0;
        // Smaller types come first, so a later type must do strictly better to win.
        for (int kind : kinds) {
            vector<int> picked(dishes.size(), 0);
            int picks = 0;
            for (size_t i = 0; i < dishes.size(); i++) {
                // Pick this dish unless its left neighbour was just picked.
                if (dishes[i] == kind && (i == 0 || picked[i - 1] == 0)) {
                    picked[i] = 1;
                    picks++;
                }
            }
            if (picks > bestPicks) {
                best = kind;
                bestPicks = picks;
            }
        }
        return best;
    }
};
