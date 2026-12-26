#include <vector>
using namespace std;

class Solution {
public:
    vector<int> buildArray(vector<int>& nums) {
        int n = nums.size();
        vector<int> ans;
        for (int i = 0; i < n; i++) {
            int named = nums[i];
            for (int j = 0; j < n; j++) {
                if (j == named) {
                    ans.push_back(nums[j]);
                    break;
                }
            }
        }
        return ans;
    }
};
