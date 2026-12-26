#include <vector>
using namespace std;

class Solution {
public:
    vector<int> buildArray(vector<int>& nums) {
        vector<int> ans(nums.size());
        for (size_t i = 0; i < nums.size(); i++) {
            int named = nums[i];
            ans[i] = nums[named];
        }
        return ans;
    }
};
