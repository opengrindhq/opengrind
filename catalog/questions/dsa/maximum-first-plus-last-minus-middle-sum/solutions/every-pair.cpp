#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int bestEndsMinusMiddle(vector<int>& nums) {
        long long best = *max_element(nums.begin(), nums.end()); // one element alone
        int n = nums.size();
        for (int i = 0; i < n; i++) {
            long long middle = 0;
            for (int j = i + 1; j < n; j++) {
                long long value = nums[i] + nums[j] - middle;
                best = max(best, value);
                middle += nums[j]; // only after scoring: nums[j] is in the middle for the next end
            }
        }
        return (int)best;
    }
};
