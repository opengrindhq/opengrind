#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    bool mergeTriplets(vector<vector<int>>& triplets, vector<int>& target) {
        int best[3] = {0, 0, 0};
        for (auto& t : triplets) {
            // A move never lowers a number, so a triplet above the target in any spot can never be used.
            if (t[0] <= target[0] && t[1] <= target[1] && t[2] <= target[2]) {
                for (int s = 0; s < 3; s++) best[s] = max(best[s], t[s]);
            }
        }
        return best[0] == target[0] && best[1] == target[1] && best[2] == target[2];
    }
};
