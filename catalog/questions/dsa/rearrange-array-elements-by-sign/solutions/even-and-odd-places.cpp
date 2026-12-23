#include <vector>
using namespace std;

class Solution {
public:
    vector<int> rearrangeArray(vector<int>& nums) {
        vector<int> result(nums.size());
        size_t even = 0;  // the next free even place, for a positive value
        size_t odd = 1;   // the next free odd place, for a negative value
        for (size_t i = 0; i < nums.size(); i++) {
            if (nums[i] > 0) {
                result[even] = nums[i];
                even += 2;
            } else {
                result[odd] = nums[i];
                odd += 2;
            }
        }
        return result;
    }
};
