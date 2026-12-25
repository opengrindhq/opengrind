#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumHappinessSum(vector<int>& happiness, int k) {
        vector<int> ranked = happiness;
        sort(ranked.begin(), ranked.end(), greater<int>());
        long long total = 0;
        for (int turn = 0; turn < k; turn++) {
            // The child picked on this turn has lost 1 on each earlier turn, but never goes below 0.
            int worth = max(ranked[turn] - turn, 0);
            total += worth;
        }
        return total;
    }
};
