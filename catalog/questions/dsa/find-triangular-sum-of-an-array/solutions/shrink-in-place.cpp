#include <vector>
using namespace std;

class Solution {
public:
    int triangularSum(vector<int>& nums) {
        int length = (int)nums.size();
        while (length > 1) {
            // Left to right: nums[i + 1] is still the old value when nums[i] is written.
            for (int i = 0; i + 1 < length; i++) {
                nums[i] = (nums[i] + nums[i + 1]) % 10;
            }
            length--;
        }
        return nums[0];
    }
};
