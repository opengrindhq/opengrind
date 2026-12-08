#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int bestEndsMinusMiddle(vector<int>& nums) {
        int n = nums.size();
        vector<long long> prefix(n + 1, 0);
        for (int k = 0; k < n; k++) prefix[k + 1] = prefix[k] + nums[k];
        long long best = LLONG_MIN;
        long long bestStart = LLONG_MIN / 4;
        for (int j = 0; j < n; j++) {
            long long candidate = max<long long>(nums[j], nums[j] - prefix[j] + bestStart);
            best = max(best, candidate);
            bestStart = max(bestStart, nums[j] + prefix[j + 1]);
        }
        return (int)best;
    }
};
