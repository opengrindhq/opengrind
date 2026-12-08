#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumSum(vector<int>& nums) {
        int n = nums.size();
        const int none = INT_MAX;
        vector<int> smallestAfter(n + 1, none);
        for (int k = n - 1; k >= 0; k--) {
            smallestAfter[k] = min(nums[k], smallestAfter[k + 1]);
        }
        int best = none, smallestBefore = none;
        for (int j = 0; j < n; j++) {
            if (smallestBefore < nums[j] && smallestAfter[j + 1] < nums[j]) {
                best = min(best, smallestBefore + nums[j] + smallestAfter[j + 1]);
            }
            smallestBefore = min(smallestBefore, nums[j]);
        }
        return best == none ? -1 : best;
    }
};
