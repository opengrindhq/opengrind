#include <vector>
using namespace std;

class Solution {
public:
    vector<int> createTargetArray(vector<int>& nums, vector<int>& index) {
        vector<int> target;
        for (size_t i = 0; i < nums.size(); i++) {
            // Insert before the element at index[i]; later values shift right.
            target.insert(target.begin() + index[i], nums[i]);
        }
        return target;
    }
};
