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
            int x = nums[i];
            // The right sum is what remains of the total without the left sum and this number.
            long long right_sum = total - left_sum - x;
            long long difference = abs(left_sum - right_sum);
            ans[i] = difference;
            left_sum += x;
        }
        return ans;
    }
};
