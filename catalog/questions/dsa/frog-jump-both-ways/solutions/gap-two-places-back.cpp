#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxJump(vector<int>& stones) {
        // Start from the first gap (all there is for two stones), then take every gap between stones two places apart.
        int best = stones[1] - stones[0];
        for (int i = 2; i < (int)stones.size(); i++) {
            best = max(best, stones[i] - stones[i - 2]);
        }
        return best;
    }
};
