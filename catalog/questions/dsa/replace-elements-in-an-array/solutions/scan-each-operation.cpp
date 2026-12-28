#include <vector>
using namespace std;

class Solution {
public:
    vector<int> arrayChange(vector<int>& nums, vector<vector<int>>& operations) {
        for (auto& op : operations) {
            int oldValue = op[0], newValue = op[1];
            for (int i = 0; i < (int)nums.size(); i++) {
                if (nums[i] == oldValue) {
                    nums[i] = newValue;
                    break;
                }
            }
        }
        return nums;
    }
};
