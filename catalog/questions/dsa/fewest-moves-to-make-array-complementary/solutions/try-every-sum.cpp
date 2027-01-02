#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minMoves(vector<int>& nums, int limit) {
        int n = (int)nums.size(), pairs = n / 2;
        vector<int> sums(pairs), firsts(pairs), lasts(pairs);
        for (int i = 0; i < pairs; i++) {
            int low = min(nums[i], nums[n - 1 - i]), high = max(nums[i], nums[n - 1 - i]);
            // One move keeps one value and sets the other to anything from 1 to limit.
            sums[i] = low + high;
            firsts[i] = low + 1;       // keep the low value, set the other to 1
            lasts[i] = high + limit;   // keep the high value, set the other to limit
        }
        int best = 2 * pairs;
        for (int total = 2; total <= 2 * limit; total++) {
            // A pair costs 0 when it makes the total now, 1 when one move can make it, and 2 otherwise.
            int cost = 0;
            for (int i = 0; i < pairs; i++) {
                if (sums[i] == total) continue;
                cost += firsts[i] <= total && total <= lasts[i] ? 1 : 2;
            }
            best = min(best, cost);
        }
        return best;
    }
};
