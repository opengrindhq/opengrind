#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int bestEndsMinusMiddle(vector<int>& nums) {
        int n = nums.size();
        vector<long long> prefix(n + 1, 0); // prefix[j] is the sum of everything before position j
        for (int k = 0; k < n; k++) prefix[k + 1] = prefix[k] + nums[k];
        // The first element alone, which is also the first start to carry.
        long long best = nums[0];
        long long bestStart = nums[0] + prefix[1];
        for (int j = 1; j < n; j++) {
            long long brings = bestStart - prefix[j]; // the carried start, minus the middle
            long long value = max<long long>(nums[j], brings + nums[j]); // alone, or with the carried start
            best = max(best, value);
            long long startValue = nums[j] + prefix[j + 1];
            bestStart = max(bestStart, startValue); // only after scoring, so no element pairs with itself
        }
        return (int)best;
    }
};
