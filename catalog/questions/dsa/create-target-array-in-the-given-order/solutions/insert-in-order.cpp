#include <vector>
using namespace std;

class Solution {
public:
    vector<int> createTargetArray(vector<int>& nums, vector<int>& index) {
        vector<int> target;
        for (size_t i = 0; i < nums.size(); i++) {
            int value = nums[i], pos = index[i];
            // Everything from pos onward moves one place right, then value goes in.
            target.insert(target.begin() + pos, value);
        }
        return target;
    }
};
