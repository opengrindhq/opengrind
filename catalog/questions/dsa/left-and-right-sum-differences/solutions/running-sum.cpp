#include <vector>
#include <cmath>

using namespace std;

class Solution {
public:
    vector<int> leftRightDifference(vector<int>& nums) {
        long long total = 0;
        for (int x : nums) {
            total += x;
        }
        long long left_sum = 0;
        vector<int> ans(nums.size());
        for (size_t i = 0; i < nums.size(); i++) {
            long long right_sum = total - left_sum - nums[i];
            ans[i] = abs(left_sum - right_sum);
            left_sum += nums[i];
        }
        return ans;
    }
};
