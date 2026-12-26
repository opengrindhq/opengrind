#include <vector>
using namespace std;

class Solution {
public:
    vector<int> reverseArray(vector<int>& nums) {
        vector<int> result;
        for (int i = (int)nums.size() - 1; i >= 0; i--) {
            result.push_back(nums[i]);
        }
        return result;
    }
};
