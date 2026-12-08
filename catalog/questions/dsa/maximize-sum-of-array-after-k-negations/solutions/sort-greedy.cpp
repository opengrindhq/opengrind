#include <vector>
#include <algorithm>
#include <numeric>

using namespace std;

class Solution {
public:
    int largestSumAfterKNegations(vector<int>& nums, int k) {
        sort(nums.begin(), nums.end());
        for (size_t i = 0; i < nums.size(); ++i) {
            if (nums[i] < 0 && k > 0) {
                nums[i] = -nums[i];
                --k;
            }
        }
        int sum = 0;
        int minVal = nums[0];
        for (int x : nums) {
            sum += x;
            minVal = min(minVal, x);
        }
        if (k % 2 == 1) {
            sum -= 2 * minVal;
        }
        return sum;
    }
};
